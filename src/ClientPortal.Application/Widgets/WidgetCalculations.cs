using System.Globalization;

namespace ClientPortal.Application.Widgets;

/// <summary>
/// The widget arithmetic, moved unchanged from the v1 WidgetService so it can be tested without a database.
/// Groups keep the order in which they first appear in the rows, as LINQ GroupBy did in v1.
/// </summary>
public static class WidgetCalculations
{
    public const int TopSellingItemCount = 10;

    public static TodaysOrdersWidget TodaysOrders(IEnumerable<StatusCount> rows)
    {
        var list = rows.ToList();
        int Count(string status) => list.Where(r => r.Status == status).Sum(r => r.Count);

        // Every status counts towards the total, including ones without a field (for example "Void").
        var total = list.Sum(r => r.Count);
        var shipped = Count("Shipped");

        return new TodaysOrdersWidget
        {
            AtWarehouse = Count("At Warehouse"),
            BackorderActive = Count("Backorder (Active)"),
            BackorderOnHold = Count("Backorder (On Hold)"),
            Shipped = shipped,
            OnHold = Count("On Hold"),
            Unknown = Count("UNKNOWN"),
            // Math.Round's default (half to even), as v1.
            FulfilmentStatusPercent = total == 0 ? 0 : (int)Math.Round((double)(100 * shipped) / total),
        };
    }

    /// <summary>Per day (first-seen order), the total per channel.</summary>
    public static IReadOnlyList<DailyChannelTotals> PerDay(IEnumerable<DailyChannelCount> rows) =>
        rows.GroupBy(r => r.Date)
            .Select(day => new DailyChannelTotals { Date = FormatDate(day.Key), Channels = ByChannel(day) })
            .ToList();

    public static SalesOrdersByChannelWidget SalesOrdersByChannel(IReadOnlyList<DailyChannelCount> rows, DateOnly today)
    {
        var monthStart = new DateOnly(today.Year, today.Month, 1);
        var quarterStart = new DateOnly(today.Year, ((today.Month - 1) / 3 * 3) + 1, 1);
        var yearStart = new DateOnly(today.Year, 1, 1);

        IReadOnlyList<ChannelTotal> Between(DateOnly from) => ByChannel(rows.Where(r => r.Date >= from && r.Date <= today));

        return new SalesOrdersByChannelWidget
        {
            Day = ByChannel(rows.Where(r => r.Date == today)),
            Month = Between(monthStart),
            Quarter = Between(quarterStart),
            Year = Between(yearStart),
        };
    }

    /// <summary>Rows must be ordered by quantity, highest first. v1 fills product id, SKU and name with the inventory number.</summary>
    public static IReadOnlyList<TopSellingItem> TopSellingItems(IEnumerable<ItemSales> rows) =>
        rows.Take(TopSellingItemCount)
            .Select((item, index) => new TopSellingItem
            {
                ProductId = item.InventoryNum,
                SoldQuantity = item.Quantity,
                SoldRank = index + 1,
                Sku = item.InventoryNum,
                Name = item.InventoryNum,
            })
            .ToList();

    public static IReadOnlyList<DailyShipMethodTotals> PerDay(IEnumerable<DailyShipMethodCount> rows) =>
        rows.GroupBy(r => r.Date)
            .Select(day => new DailyShipMethodTotals
            {
                Date = FormatDate(day.Key),
                Methods = day.GroupBy(r => r.Method).Select(m => new ShipMethodTotal { Name = m.Key, Total = m.Sum(r => r.Count) }).ToList(),
            })
            .ToList();

    public static AsnWidget Asn(IReadOnlyList<StatusCount> rows) => new()
    {
        PendingCount = FirstCount(rows, "Pending"),
        ReceivedCount = FirstCount(rows, "Received"),
        PartialReceiptCount = FirstCount(rows, "Partial Receipt"),
        CancelledCount = FirstCount(rows, "Cancelled"),
    };

    public static InventoryWidget Inventory(IReadOnlyList<StatusCount> rows) => new()
    {
        LowStockProductCount = FirstCount(rows, "Low Inventory"),
        OutOfStockProductCount = FirstCount(rows, "Out of Stock"),
        DamagedProductCount = FirstCount(rows, "Damaged"),
    };

    /// <summary>v1 converted the view's text ids to numbers with Convert.ToInt32: null is 0, non-numeric text fails.</summary>
    public static TopReturnedItem TopReturnedItem(TopReturnedItemRow row) => new()
    {
        ProductId = Convert.ToInt32(row.ProductId, CultureInfo.InvariantCulture),
        ReturnQuantity = row.ReturnQuantity,
        ReturnRank = row.ReturnRank,
        Sku = Convert.ToInt32(row.Sku, CultureInfo.InvariantCulture),
        Name = row.Name ?? string.Empty,
    };

    private static IReadOnlyList<ChannelTotal> ByChannel(IEnumerable<DailyChannelCount> rows) =>
        rows.GroupBy(r => r.Channel).Select(g => new ChannelTotal { Name = g.Key, Total = g.Sum(r => r.Count) }).ToList();

    /// <summary>v1 took the first row with the status (the views have one per status).</summary>
    private static int FirstCount(IEnumerable<StatusCount> rows, string status) =>
        rows.FirstOrDefault(r => r.Status == status)?.Count ?? 0;

    private static string FormatDate(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
