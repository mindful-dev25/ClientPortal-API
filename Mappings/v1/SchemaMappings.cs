using System.Diagnostics.CodeAnalysis;
using ClientPortal_API.DTOs.v1;
using ClientPortal_API.DTOs.v1.Asn;
using ClientPortal_API.DTOs.v1.Inventory;
using ClientPortal_API.DTOs.v1.Order;
using ClientPortal_API.Schemas.v1;

namespace ClientPortal_API.Mappings.v1;

/// <summary>
/// Schema (stored-procedure JSON / EF view) to DTO mappings. These replace AutoMapper 12, which has
/// unfixed high-severity advisories (fixes exist only in the commercially licensed v15+). See plan Phase 2.
/// <para>
/// They copy AutoMapper's behaviour exactly, which <c>Unit/MappingEquivalenceTests</c> checks against AutoMapper:
/// members match by name ignoring case; a null object maps to null; a null list maps to an empty list;
/// <c>int</c> to <c>bool</c> is "not zero"; <c>string</c> to <c>int</c> uses <see cref="Convert.ToInt32(string)"/>.
/// </para>
/// </summary>
public static class SchemaMappings
{
    // ---------- Orders ----------

    /// <summary>OrderSchema.Order → OrderDTO.GetOrder. Not set here: AuthCode, AuthCodeExcelFile, AuthCodePackSlip.</summary>
    [return: NotNullIfNotNull(nameof(source))]
    public static OrderDTO.GetOrder? ToDto(this OrderSchema.Order? source) => source is null ? null : new OrderDTO.GetOrder
    {
        ClientId = source.ClientId,
        ClientName = source.ClientName,
        Status = source.Status,
        IsInternal = source.IsInternal,
        OrderId = source.OrderId,
        ClientReference = source.ClientReference,
        OwdReference = source.OwdReference,
        OrderType = source.OrderType,
        PoNumber = source.PoNumber,
        Source = source.Source,
        Subtotal = source.Subtotal,
        OrderDiscount = source.OrderDiscount,
        SalesTax = source.SalesTax,
        ShipHandlingFee = source.ShipHandlingFee,
        OrderTotal = source.OrderTotal,
        IsGiftOrder = source.IsGiftOrder,
        OwdCoupon = source.OwdCoupon,
        BackorderLevel = source.BackorderLevel,
        isVoid = source.isVoid,
        isShipping = source.isShipping,
        Billing = source.Billing.ToDto(),
        Shipping = source.Shipping.ToDto(),
        ActualShipMethod = source.ActualShipMethod,
        ShipPaymentType = source.ShipPaymentType,
        ShipAccount = source.ShipAccount,
        InsuranceAmount = source.InsuranceAmount,
        IsCalltag = source.IsCalltag,
        IsCod = source.IsCod,
        requestSaturdayDelivery = source.requestSaturdayDelivery,
        avsOveride = source.avsOveride,
        requestSignatureConfirmation = source.requestSignatureConfirmation,
        aesItn = source.aesItn,
        LineItems = MapList<OrderSchema.LineItem, OrderDTO.LineItem>(source.LineItems, ToDto),
        PackageShipment = MapList<OrderSchema.PackageShipment, OrderDTO.PackageShipment>(source.PackageShipment, ToDto),
        Comments = source.Comments,
        Notes = source.Notes,
        Created = source.Created,
        Released = source.Released,
        Shipped = source.Shipped,
        Packages = source.Packages,
        PredictedShipCost = source.PredictedShipCost,
        WeightLbs = source.WeightLbs,
        TrackingNumber = source.TrackingNumber,
        ShippedLines = source.ShippedLines,
        ShippedUnits = source.ShippedUnits,
        CheckDeposited = source.CheckDeposited,
        CheckDate = source.CheckDate,
        OrderSkus = source.OrderSkus,
        ShippedSkus = source.ShippedSkus,
        ShipLocationCode = source.ShipLocationCode,
        GroupName = source.GroupName,
        Sla = source.Sla,
        ShippedTime = source.ShippedTime,
        OrderEvents = MapList<OrderSchema.OrderEvent, OrderDTO.OrderEvent>(source.OrderEvents, ToDto),
        HadDcHold = source.HadDcHold,
        PickStatus = source.PickStatus,
        Facility = source.Facility,
        DutyAndTaxes = source.DutyAndTaxes,
        OrderPackSlip = source.OrderPackSlip,
    };

    /// <summary>OrderSchema.OrderEvent → OrderDTO.OrderEvent.</summary>
    [return: NotNullIfNotNull(nameof(source))]
    public static OrderDTO.OrderEvent? ToDto(this OrderSchema.OrderEvent? source) => source is null ? null : new OrderDTO.OrderEvent
    {
        EventId = source.EventId,
        EventType = source.EventType,
        EventMessage = source.EventMessage,
        EventStamp = source.EventStamp,
        Creator = source.Creator,
    };

    /// <summary>OrderSchema.LineItem → OrderDTO.LineItem.</summary>
    [return: NotNullIfNotNull(nameof(source))]
    public static OrderDTO.LineItem? ToDto(this OrderSchema.LineItem? source) => source is null ? null : new OrderDTO.LineItem
    {
        LineItemId = source.LineItemId,
        IsInternal = source.IsInternal,
        InventoryId = source.InventoryId,
        Sku = source.Sku,
        LineDescription = source.LineDescription,
        QtyRequested = source.QtyRequested,
        QtyShipped = source.QtyShipped,
        QtyOnHand = source.QtyOnHand,
        QuantityBackordered = source.QuantityBackordered,
        UnitPrice = source.UnitPrice,
        LineDiscount = source.LineDiscount,
        ExtendedPrice = source.ExtendedPrice,
        Color = source.Color,
        Size = source.Size,
        IsKitItem = source.IsKitItem,
    };

    /// <summary>OrderSchema.Shipping → OrderDTO.Shipping.</summary>
    [return: NotNullIfNotNull(nameof(source))]
    public static OrderDTO.Shipping? ToDto(this OrderSchema.Shipping? source) => source is null ? null : new OrderDTO.Shipping
    {
        ShippingFirstName = source.ShippingFirstName,
        ShippingLastName = source.ShippingLastName,
        ShippingAddress1 = source.ShippingAddress1,
        ShippingAddress2 = source.ShippingAddress2,
        ShippingCity = source.ShippingCity,
        ShippingState = source.ShippingState,
        ShippingZip = source.ShippingZip,
        ShippingCountry = source.ShippingCountry,
        ShippingPhone = source.ShippingPhone,
        ShippingFax = source.ShippingFax,
        ShippingEmail = source.ShippingEmail,
        ShipMethod = source.ShipMethod,
        ShipMethodRef = source.ShipMethodRef,
        ShippingCompanyName = source.ShippingCompanyName,
    };

    /// <summary>OrderSchema.Billing → OrderDTO.Billing.</summary>
    [return: NotNullIfNotNull(nameof(source))]
    public static OrderDTO.Billing? ToDto(this OrderSchema.Billing? source) => source is null ? null : new OrderDTO.Billing
    {
        BillingFirstName = source.BillingFirstName,
        BillingLastName = source.BillingLastName,
        BillingCompany = source.BillingCompany,
        BillingAddress1 = source.BillingAddress1,
        BillingAddress2 = source.BillingAddress2,
        BillingCity = source.BillingCity,
        BillingState = source.BillingState,
        BillingZip = source.BillingZip,
        BillingCountry = source.BillingCountry,
        BillingPhone = source.BillingPhone,
        BillingEmail = source.BillingEmail,
        BillingFax = source.BillingFax,
    };

    /// <summary>OrderSchema.PackageShipment → OrderDTO.PackageShipment.</summary>
    [return: NotNullIfNotNull(nameof(source))]
    public static OrderDTO.PackageShipment? ToDto(this OrderSchema.PackageShipment? source) => source is null ? null : new OrderDTO.PackageShipment
    {
        ShippedDate = source.ShippedDate,
        Carrier = source.Carrier,
        TrackingNo = source.TrackingNo,
        Weight = source.Weight,
        Rate = source.Rate,
        DeclaredValue = source.DeclaredValue,
        AVSOveride = source.AVSOveride,
        AESItn = source.AESItn,
        RequestSaturdayDelivery = source.RequestSaturdayDelivery,
        RequestSignatureConfirmation = source.RequestSignatureConfirmation,
    };

    // ---------- ASNs ----------

    /// <summary>AsnSchema.Asn → AsnDTO.GetAsn.</summary>
    [return: NotNullIfNotNull(nameof(source))]
    public static AsnDTO.GetAsn? ToDto(this AsnSchema.Asn? source) => source is null ? null : new AsnDTO.GetAsn
    {
        ClientFKey = source.ClientFKey,
        ASNId = source.ASNId,
        ASNReference = source.ASNReference,
        ASNStatus = source.ASNStatus,
        ShipperName = source.ShipperName,
        ExpectedDate = source.ExpectedDate,
        HasBlind = source.HasBlind != 0,
        IsAutorelease = source.IsAutorelease != 0,
        CartonCount = source.CartonCount,
        PalletCount = source.PalletCount,
        ClientRef = source.ClientRef,
        ClientPo = source.ClientPo,
        CreatedDate = source.CreatedDate,
        Facility = source.Facility,
        Carrier = source.Carrier,
        Notes = source.Notes,
        CreatedBy = source.CreatedBy,
        HasOwdLabels = source.HasOwdLabels != 0,
        items = MapList<AsnSchema.AsnItem, AsnDTO.AsnItem>(source.items, ToDto),
        receives = MapList<AsnSchema.AsnReceive, AsnDTO.AsnReceive>(source.receives, ToDto),
    };

    /// <summary>AsnSchema.AsnItem → AsnDTO.AsnItem.</summary>
    [return: NotNullIfNotNull(nameof(source))]
    public static AsnDTO.AsnItem? ToDto(this AsnSchema.AsnItem? source) => source is null ? null : new AsnDTO.AsnItem
    {
        Id = source.Id,
        Description = source.Description,
        SKU = source.SKU,
        Title = source.Title,
        InventoryId = source.InventoryId,
        Expected = source.Expected,
        Received = source.Received,
    };

    /// <summary>AsnSchema.AsnReceive → AsnDTO.AsnReceive.</summary>
    [return: NotNullIfNotNull(nameof(source))]
    public static AsnDTO.AsnReceive? ToDto(this AsnSchema.AsnReceive? source) => source is null ? null : new AsnDTO.AsnReceive
    {
        ReceiveDate = source.ReceiveDate,
        ReceiveMin = source.ReceiveMin,
        ReceiveBy = source.ReceiveBy,
        ReceiveCartons = source.ReceiveCartons,
        ReceivePallets = source.ReceivePallets,
        ReceiveNotes = source.ReceiveNotes,
    };

    // ---------- Inventory ----------

    /// <summary>InventorySchema.Inventory → InventoryDTO.GetInventory.</summary>
    [return: NotNullIfNotNull(nameof(source))]
    public static InventoryDTO.GetInventory? ToDto(this InventorySchema.Inventory? source) => source is null ? null : new InventoryDTO.GetInventory
    {
        InventoryID = source.InventoryID,
        ClientID = source.ClientID,
        ClientName = source.ClientName,
        isInternal = source.isInternal,
        SKU = source.SKU,
        Supplier = source.Supplier,
        Title = source.Title,
        Keywords = source.Keywords,
        RetailPrice = source.RetailPrice,
        Notes = source.Notes,
        IsActive = source.IsActive,
        AlertStockLevel = source.AlertStockLevel,
        Created = source.Created,
        LastModified = source.LastModified,
        Color = source.Color,
        Size = source.Size,
        SupplierCost = source.SupplierCost,
        SupplierSKU = source.SupplierSKU,
        Pounds = source.Pounds,
        CustomsDesc = source.CustomsDesc,
        CustomsValue = source.CustomsValue,
        UPSBarcode = source.UPSBarcode,
        ISBNBarcode = source.ISBNBarcode,
        QtyAvailable = source.QtyAvailable,
        GroupCode = source.GroupCode,
        DefaultFacilityCode = source.DefaultFacilityCode,
        CaseQty = source.CaseQty,
        BulkyPick = source.BulkyPick,
        BulkyPack = source.BulkyPack,
        OWDDimensions = source.OWDDimensions,
        Length = source.Length,
        Width = source.Width,
        Height = source.Height,
        CubicFeet = source.CubicFeet,
        containsDocumentOnly = source.containsDocumentOnly,
        description = source.description,
        reorderAt = source.reorderAt,
        packURL = source.packURL,
        UPC = source.UPC,
        HSCode = source.HSCode,
        AvailableStockLevels = MapList<InventorySchema.AvailableStockLevels, InventoryDTO.AvailableStockLevels>(source.AvailableStockLevels, ToDto),
        IsAutoInventory = source.IsAutoInventory,
        ScanRequired = source.ScanRequired,
        IsInsert = source.IsInsert,
        TrackLots = source.TrackLots,
        ShipSystemWeight = source.ShipSystemWeight,
        PackingInstructions = MapList<InventorySchema.PackagingInstructions, InventoryDTO.PackagingInstructions>(source.PackingInstructions, ToDto),
        AdditionalIDs = source.AdditionalIDs,
        ImageURL = source.ImageURL,
        KitComponents = MapList<InventorySchema.KitComponents, InventoryDTO.KitComponents>(source.KitComponents, ToDto),
    };

    /// <summary>InventorySchema.AvailableStockLevels → InventoryDTO.AvailableStockLevels.</summary>
    [return: NotNullIfNotNull(nameof(source))]
    public static InventoryDTO.AvailableStockLevels? ToDto(this InventorySchema.AvailableStockLevels? source) => source is null ? null : new InventoryDTO.AvailableStockLevels
    {
        Facility = source.Facility,
        UnitsAvailable = source.UnitsAvailable,
    };

    /// <summary>InventorySchema.KitComponents → InventoryDTO.KitComponents.</summary>
    [return: NotNullIfNotNull(nameof(source))]
    public static InventoryDTO.KitComponents? ToDto(this InventorySchema.KitComponents? source) => source is null ? null : new InventoryDTO.KitComponents
    {
        ComponentSKU = source.ComponentSKU,
        Qty = source.Qty,
    };

    /// <summary>InventorySchema.PackagingInstructions → InventoryDTO.PackagingInstructions.</summary>
    [return: NotNullIfNotNull(nameof(source))]
    public static InventoryDTO.PackagingInstructions? ToDto(this InventorySchema.PackagingInstructions? source) => source is null ? null : new InventoryDTO.PackagingInstructions
    {
        PackingInstructions = source.PackingInstructions,
    };

    // ---------- Order updates ----------

    /// <summary>UpdateOrderSchema.UpdateOrder → UpdateOrderDTO.UpdateOrderResponse.</summary>
    [return: NotNullIfNotNull(nameof(source))]
    public static UpdateOrderDTO.UpdateOrderResponse? ToDto(this UpdateOrderSchema.UpdateOrder? source) => source is null ? null : new UpdateOrderDTO.UpdateOrderResponse
    {
        Success = source.Success,
        Message = source.Message,
    };

    // ---------- Widgets ----------

    /// <summary>Widget.PromisesMet → WidgetDTO.GetPromisesMet.</summary>
    [return: NotNullIfNotNull(nameof(source))]
    public static WidgetDTO.GetPromisesMet? ToDto(this Widget.PromisesMet? source) => source is null ? null : new WidgetDTO.GetPromisesMet
    {
        OnTimePercent = source.OnTimePercent,
        FulfilmentAccuracyPercent = source.FulfilmentAccuracyPercent,
        FulfilmentSavings = source.FulfilmentSavings,
    };

    /// <summary>Widget.Receives → WidgetDTO.GetReceives.</summary>
    [return: NotNullIfNotNull(nameof(source))]
    public static WidgetDTO.GetReceives? ToDto(this Widget.Receives? source) => source is null ? null : new WidgetDTO.GetReceives
    {
        Total = source.Total,
        Nonconforming = source.Nonconforming,
    };

    /// <summary>Widget.AverageReturns → WidgetDTO.GetAverageReturns.</summary>
    [return: NotNullIfNotNull(nameof(source))]
    public static WidgetDTO.GetAverageReturns? ToDto(this Widget.AverageReturns? source) => source is null ? null : new WidgetDTO.GetAverageReturns
    {
        Total = source.Total,
    };

    /// <summary>Widget.AverageUnitsReturned → WidgetDTO.GetAverageUnitsReturned.</summary>
    [return: NotNullIfNotNull(nameof(source))]
    public static WidgetDTO.GetAverageUnitsReturned? ToDto(this Widget.AverageUnitsReturned? source) => source is null ? null : new WidgetDTO.GetAverageUnitsReturned
    {
        Total = source.Total,
    };

    /// <summary>Widget.TopReturnedItems → WidgetDTO.GetTopReturnedItems.</summary>
    [return: NotNullIfNotNull(nameof(source))]
    public static WidgetDTO.GetTopReturnedItems? ToDto(this Widget.TopReturnedItems? source) => source is null ? null : new WidgetDTO.GetTopReturnedItems
    {
        ProductId = Convert.ToInt32(source.ProductId),
        returnQuantity = source.ReturnQuantity,
        returnRank = source.ReturnRank,
        Sku = Convert.ToInt32(source.Sku),
        Name = source.Name,
    };

    private static List<TOut> MapList<TIn, TOut>(List<TIn>? source, Func<TIn, TOut?> map)
        where TIn : class
        where TOut : class
        => source is null ? new List<TOut>() : source.Select(item => map(item)!).ToList();
}
