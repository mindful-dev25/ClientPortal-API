using System.ComponentModel.DataAnnotations.Schema;

namespace ClientPortal.Infrastructure.Persistence.Views;

// Rows of the widget views, mapped exactly as the v1 DataContext mapped them (same view and column
// names). Keyless and read-only. Properties without [Column] use the property name as the column name.

internal sealed class OrderCountByStatusView
{
    [Column("client_id")] public int ClientId { get; set; }
    [Column("order_status")] public string? OrderStatus { get; set; }
    [Column("order_count")] public int OrderCount { get; set; }
    /// <summary>Text, "MM/dd/yyyy".</summary>
    [Column("order_date")] public string? OrderDate { get; set; }
}

internal sealed class OrderShippedCountByChannelView
{
    [Column("client_id")] public int ClientId { get; set; }
    /// <summary>Text, "MM/dd/yyyy".</summary>
    [Column("order_ship_date")] public string? ShipDate { get; set; }
    [Column("order_channel")] public string? Channel { get; set; }
    [Column("order_count")] public int Total { get; set; }
}

internal sealed class OrderCountByChannelView
{
    [Column("client_id")] public int ClientId { get; set; }
    [Column("order_channel")] public string? OrderChannel { get; set; }
    [Column("order_count")] public int OrderCount { get; set; }
    /// <summary>Text, "MM/dd/yyyy".</summary>
    [Column("order_date")] public string? OrderDate { get; set; }
}

internal sealed class InventoryQtySoldView
{
    [Column("client_id")] public int ClientId { get; set; }
    [Column("inventory_num")] public string? InventoryNum { get; set; }
    [Column("inventory_count")] public int InventoryCount { get; set; }
}

internal sealed class SalesOrdersByShipMethodView
{
    public int ClientId { get; set; }
    public DateTime Date { get; set; }
    public string? Method { get; set; }
    public int Total { get; set; }
}

internal sealed class PromisesMetView
{
    public int ClientId { get; set; }
    public int OnTimePercent { get; set; }
    public int FulfilmentAccuracyPercent { get; set; }
    public int FulfilmentSavings { get; set; }
}

internal sealed class AsnCountByStatusView
{
    [Column("client_id")] public int ClientId { get; set; }
    [Column("asn_status")] public string? AsnStatus { get; set; }
    [Column("asn_count")] public int AsnCount { get; set; }
}

internal sealed class ReceivesView
{
    public int ClientId { get; set; }
    public int Total { get; set; }
    public int Nonconforming { get; set; }
}

internal sealed class InventoryCountByStatusView
{
    [Column("client_id")] public int ClientId { get; set; }
    [Column("inventory_status")] public string? InventoryStatus { get; set; }
    [Column("inventory_count")] public int InventoryCount { get; set; }
}

internal sealed class ReturnedOrdersView
{
    public int ClientId { get; set; }
    public DateTime Date { get; set; }
    public string? Channel { get; set; }
    public int Total { get; set; }
}

internal sealed class ReturnedUnitsView
{
    public int ClientId { get; set; }
    public DateTime Date { get; set; }
    public string? Channel { get; set; }
    public int Total { get; set; }
}

internal sealed class AverageReturnsView
{
    public int ClientId { get; set; }
    public int Total { get; set; }
}

internal sealed class AverageUnitsReturnedView
{
    public int ClientId { get; set; }
    public int Total { get; set; }
}

internal sealed class TopReturnedItemsView
{
    public int ClientId { get; set; }
    public string? ProductId { get; set; }
    public int ReturnQuantity { get; set; }
    public int ReturnRank { get; set; }
    public string? Sku { get; set; }
    public string? Name { get; set; }
}
