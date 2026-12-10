using System.Text.Json;
using ClientPortal.Application.Widgets;

namespace ClientPortal.UnitTests.Features;

/// <summary>The widget arithmetic moved from the v1 WidgetService; each test pins one v1 behaviour.</summary>
public sealed class WidgetCalculationsTests
{
    [Fact]
    public void Todays_orders_map_each_status_and_the_shipped_percentage()
    {
        var widget = WidgetCalculations.TodaysOrders(new[]
        {
            new StatusCount("At Warehouse", 1),
            new StatusCount("Backorder (Active)", 2),
            new StatusCount("Backorder (On Hold)", 3),
            new StatusCount("Shipped", 4),
            new StatusCount("On Hold", 5),
            new StatusCount("UNKNOWN", 6),
            new StatusCount("Void", 9), // counts towards the total, but v1 never filled "void"
        });

        Assert.Equal(new TodaysOrdersWidget
        {
            AtWarehouse = 1, BackorderActive = 2, BackorderOnHold = 3, Shipped = 4, OnHold = 5, Void = 0, Unknown = 6,
            FulfilmentStatusPercent = 13, // 400 / 30 = 13.3
        }, widget);
    }

    [Theory]
    [InlineData(1, 8, 12)]  // 12.5 rounds to even
    [InlineData(3, 8, 38)]  // 37.5 rounds to even
    [InlineData(0, 0, 0)]   // no orders today
    public void Todays_orders_percentage_rounds_half_to_even(int shipped, int total, int expected)
    {
        var rows = new List<StatusCount> { new("Shipped", shipped) };
        if (total > shipped)
        {
            rows.Add(new StatusCount("At Warehouse", total - shipped));
        }

        Assert.Equal(expected, WidgetCalculations.TodaysOrders(rows).FulfilmentStatusPercent);
    }

    [Fact]
    public void Todays_orders_tolerate_a_null_status()
    {
        var widget = WidgetCalculations.TodaysOrders(new[] { new StatusCount(null, 2), new StatusCount("Shipped", 2) });

        Assert.Equal(50, widget.FulfilmentStatusPercent);
    }

    [Fact]
    public void Per_day_keeps_the_row_order_and_sums_each_channel()
    {
        var days = WidgetCalculations.PerDay(new[]
        {
            new DailyChannelCount(new DateOnly(2026, 3, 2), "Web", 4),
            new DailyChannelCount(new DateOnly(2026, 3, 1), "Web", 1),
            new DailyChannelCount(new DateOnly(2026, 3, 2), "Web", 2),
            new DailyChannelCount(new DateOnly(2026, 3, 2), "Amazon", 7),
        });

        Assert.Equal(new[] { "2026-03-02", "2026-03-01" }, days.Select(d => d.Date));
        Assert.Equal(new[] { ("Web", 6), ("Amazon", 7) }, days[0].Channels.Select(c => (c.Name!, c.Total)));
    }

    [Fact]
    public void Sales_by_channel_uses_day_month_quarter_and_year_windows_up_to_today()
    {
        var today = new DateOnly(2026, 5, 20);
        var rows = new[]
        {
            new DailyChannelCount(today, "Web", 1),
            new DailyChannelCount(new DateOnly(2026, 5, 1), "Web", 10),      // month
            new DailyChannelCount(new DateOnly(2026, 4, 1), "Web", 100),     // quarter (Q2 starts 1 April)
            new DailyChannelCount(new DateOnly(2026, 3, 31), "Web", 1000),   // year only
            new DailyChannelCount(new DateOnly(2025, 12, 31), "Web", 10000), // last year: never
            new DailyChannelCount(new DateOnly(2026, 5, 21), "Web", 100000), // future: never
        };

        var widget = WidgetCalculations.SalesOrdersByChannel(rows, today);

        Assert.Equal(1, Assert.Single(widget.Day).Total);
        Assert.Equal(11, Assert.Single(widget.Month).Total);
        Assert.Equal(111, Assert.Single(widget.Quarter).Total);
        Assert.Equal(1111, Assert.Single(widget.Year).Total);
    }

    [Fact]
    public void Top_selling_items_take_ten_and_rank_from_one_with_the_inventory_number_everywhere()
    {
        var rows = Enumerable.Range(1, 12).Select(i => new ItemSales($"SKU{i}", 100 - i)).ToList();

        var items = WidgetCalculations.TopSellingItems(rows);

        Assert.Equal(10, items.Count);
        Assert.Equal(new TopSellingItem { ProductId = "SKU1", Sku = "SKU1", Name = "SKU1", SoldQuantity = 99, SoldRank = 1 }, items[0]);
        Assert.Equal(10, items[^1].SoldRank);
    }

    [Fact]
    public void Ship_methods_per_day_group_by_method()
    {
        var days = WidgetCalculations.PerDay(new[]
        {
            new DailyShipMethodCount(new DateOnly(2026, 1, 5), "UPS", 3),
            new DailyShipMethodCount(new DateOnly(2026, 1, 5), "UPS", 1),
            new DailyShipMethodCount(new DateOnly(2026, 1, 5), "FedEx", 2),
        });

        var day = Assert.Single(days);
        Assert.Equal("2026-01-05", day.Date);
        Assert.Equal(new[] { ("UPS", 4), ("FedEx", 2) }, day.Methods.Select(m => (m.Name, m.Total)));
    }

    [Fact]
    public void Asn_and_inventory_take_the_count_of_each_known_status()
    {
        var asn = WidgetCalculations.Asn(new[]
        {
            new StatusCount("Pending", 1), new StatusCount("Received", 2), new StatusCount("Partial Receipt", 3),
            new StatusCount("Cancelled", 4), new StatusCount("Something else", 99),
        });
        var inventory = WidgetCalculations.Inventory(new[] { new StatusCount("Out of Stock", 5) });

        Assert.Equal(new AsnWidget { PendingCount = 1, ReceivedCount = 2, PartialReceiptCount = 3, CancelledCount = 4 }, asn);
        Assert.Equal(new InventoryWidget { OutOfStockProductCount = 5 }, inventory);
    }

    [Fact]
    public void Top_returned_item_ids_become_numbers_as_in_v1()
    {
        Assert.Equal(new TopReturnedItem { ProductId = 12, ReturnQuantity = 3, ReturnRank = 1, Sku = 0, Name = "" },
            WidgetCalculations.TopReturnedItem(new TopReturnedItemRow("12", 3, 1, null, null)));
        Assert.Throws<FormatException>(() => WidgetCalculations.TopReturnedItem(new TopReturnedItemRow("ABC-1", 3, 1, "1", "n")));
    }

    [Fact]
    public void Json_names_match_v1()
    {
        Assert.Equal("""{"productId":1,"returnQuantity":2,"soldRank":3,"sku":4,"name":"n"}""",
            JsonSerializer.Serialize(new TopReturnedItem { ProductId = 1, ReturnQuantity = 2, ReturnRank = 3, Sku = 4, Name = "n" }));
        Assert.Equal("""{"productId":"p","soldQuantity":2,"soldRank":1,"sku":"p","name":"p"}""",
            JsonSerializer.Serialize(new TopSellingItem { ProductId = "p", SoldQuantity = 2, SoldRank = 1, Sku = "p", Name = "p" }));
        Assert.Equal("""{"onTimePercent":1,"fulfilmentAccuracyPercent":2,"fulfilmentSavings":3}""",
            JsonSerializer.Serialize(new PromisesMetWidget { OnTimePercent = 1, FulfilmentAccuracyPercent = 2, FulfilmentSavings = 3 }));
        Assert.Equal("""{"pendingCount":0,"receivedCount":0,"partialReceiptCount":0,"cancelledCount":0}""", JsonSerializer.Serialize(new AsnWidget()));
        Assert.Equal("""{"total":0,"nonconforming":0}""", JsonSerializer.Serialize(new ReceivesWidget()));
        Assert.Equal("""{"lowStockProductCount":0,"outOfStockProductCount":0,"damagedProductCount":0}""", JsonSerializer.Serialize(new InventoryWidget()));
        Assert.Equal("""{"day":[],"month":[],"quarter":[],"year":[]}""", JsonSerializer.Serialize(new SalesOrdersByChannelWidget()));
        Assert.Equal("""{"date":"d","methods":[{"name":"UPS","total":1}]}""",
            JsonSerializer.Serialize(new DailyShipMethodTotals { Date = "d", Methods = [new ShipMethodTotal { Name = "UPS", Total = 1 }] }));
    }
}
