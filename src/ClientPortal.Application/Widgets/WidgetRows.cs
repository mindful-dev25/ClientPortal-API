namespace ClientPortal.Application.Widgets;

// Rows read from the widget views. The repository converts storage formats (for example "MM/dd/yyyy"
// strings) to real types; the service does the grouping and arithmetic.

/// <summary>A count for one status (order, ASN or inventory status).</summary>
public sealed record StatusCount(string? Status, int Count);

/// <summary>A count for one day and sales channel.</summary>
public sealed record DailyChannelCount(DateOnly Date, string? Channel, int Count);

/// <summary>A count for one day and ship method.</summary>
public sealed record DailyShipMethodCount(DateOnly Date, string Method, int Count);

/// <summary>Units sold of one inventory item.</summary>
public sealed record ItemSales(string? InventoryNum, int Quantity);

public sealed record PromisesMetRow(int OnTimePercent, int FulfilmentAccuracyPercent, int FulfilmentSavings);

public sealed record ReceivesRow(int Total, int Nonconforming);

public sealed record TopReturnedItemRow(string? ProductId, int ReturnQuantity, int ReturnRank, string? Sku, string? Name);
