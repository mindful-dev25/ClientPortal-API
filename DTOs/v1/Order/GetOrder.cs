using System.Text.Json.Serialization;

namespace ClientPortal_API.DTOs.v1.Order
{
    public partial class OrderDTO
    {
        public class GetOrder
        {
            [JsonPropertyName("clientId")]
            public int ClientId { get; set; }

            [JsonPropertyName("clientName")]
            public string ClientName { get; set; }

            [JsonPropertyName("status")]
            public string Status { get; set; }

            [JsonPropertyName("isInternal")]
            public int IsInternal { get; set; }

            [JsonPropertyName("orderId")]
            public int OrderId { get; set; }

            [JsonPropertyName("clientReference")]
            public string ClientReference { get; set; }

            [JsonPropertyName("owdReference")]
            public string OwdReference { get; set; }

            [JsonPropertyName("orderType")]
            public string OrderType { get; set; }

            [JsonPropertyName("poNumber")]
            public string PoNumber { get; set; }

            [JsonPropertyName("source")]
            public string Source { get; set; }

            [JsonPropertyName("subtotal")]
            public decimal Subtotal { get; set; }

            [JsonPropertyName("orderDiscount")]
            public decimal OrderDiscount { get; set; }

            [JsonPropertyName("salesTax")]
            public decimal SalesTax { get; set; }

            [JsonPropertyName("shipHandlingFee")]
            public decimal ShipHandlingFee { get; set; }

            [JsonPropertyName("orderTotal")]
            public decimal OrderTotal { get; set; }

            [JsonPropertyName("isGiftOrder")]
            public int IsGiftOrder { get; set; }

            [JsonPropertyName("owdCoupon")]
            public string OwdCoupon { get; set; }

            [JsonPropertyName("backorderLevel")]
            public int BackorderLevel { get; set; }

            [JsonPropertyName("isVoid")]
            public int isVoid { get; set; }

            [JsonPropertyName("isShipping")]
            public int isShipping { get; set; }

            [JsonPropertyName("billing")]
            public Billing Billing { get; set; }

            [JsonPropertyName("shipping")]
            public Shipping Shipping { get; set; }

            [JsonPropertyName("actualShipMethod")]
            public string ActualShipMethod { get; set; }

            [JsonPropertyName("shipPaymentType")]
            public string ShipPaymentType { get; set; }

            [JsonPropertyName("shipAccount")]
            public string ShipAccount { get; set; }

            [JsonPropertyName("insuranceAmount")]
            public decimal InsuranceAmount { get; set; }

            [JsonPropertyName("isCalltag")]
            public string IsCalltag { get; set; }

            [JsonPropertyName("isCod")]
            public bool IsCod { get; set; }

            [JsonPropertyName("requestSaturdayDelivery")]
            public bool requestSaturdayDelivery { get; set; }

            [JsonPropertyName("avsOveride")]
            public bool avsOveride { get; set; }

            [JsonPropertyName("requestSignatureConfirmation")]
            public bool requestSignatureConfirmation { get; set; }

            [JsonPropertyName("aesItn")]
            public string aesItn { get; set; }

            [JsonPropertyName("lineItems")]
            public List<LineItem>? LineItems { get; set; }

            [JsonPropertyName("packageShipment")]
            public List<PackageShipment>? PackageShipment { get; set; }

            [JsonPropertyName("comments")]
            public string Comments { get; set; }

            [JsonPropertyName("notes")]
            public string Notes { get; set; }

            [JsonPropertyName("created")]
            public string Created { get; set; }

            [JsonPropertyName("released")]
            public string Released { get; set; }

            [JsonPropertyName("shipped")]
            public string Shipped { get; set; }

            [JsonPropertyName("packages")]
            public int Packages { get; set; }

            [JsonPropertyName("predictedShipCost")]
            public decimal PredictedShipCost { get; set; }

            [JsonPropertyName("weightLbs")]
            public decimal WeightLbs { get; set; }

            [JsonPropertyName("trackingNumber")]
            public string TrackingNumber { get; set; }

            [JsonPropertyName("shippedLines")]
            public int ShippedLines { get; set; }

            [JsonPropertyName("shippedUnits")]
            public int ShippedUnits { get; set; }

            [JsonPropertyName("checkDeposited")]
            public decimal CheckDeposited { get; set; }

            [JsonPropertyName("checkDate")]
            public string CheckDate { get; set; }

            [JsonPropertyName("orderSkus")]
            public string OrderSkus { get; set; }

            [JsonPropertyName("shippedSkus")]
            public string ShippedSkus { get; set; }

            [JsonPropertyName("shipLocationCode")]
            public string ShipLocationCode { get; set; }

            [JsonPropertyName("groupName")]
            public string GroupName { get; set; }

            [JsonPropertyName("sla")]
            public string Sla { get; set; }

            [JsonPropertyName("shippedTime")]
            public string ShippedTime { get; set; }

            [JsonPropertyName("orderEvents")]
            public List<OrderEvent> OrderEvents { get; set; }

            [JsonPropertyName("hadDcHold")]
            public int HadDcHold { get; set; }

            [JsonPropertyName("pickStatus")]
            public int PickStatus { get; set; }

            [JsonPropertyName("facilityCode")]
            public string? Facility { get; set; }

            [JsonPropertyName("dutyAndTaxes")]
            public decimal? DutyAndTaxes { get; set; }

            [JsonPropertyName("orderPackSlip")]
            public string? OrderPackSlip { get; set; }

            [JsonPropertyName("authCode")]
            public string? AuthCode { get; set; }

            [JsonPropertyName("authCodeExcelFile")]
            public string? AuthCodeExcelFile { get; set; }

            [JsonPropertyName("authCodePackSlip")]
            public string? AuthCodePackSlip { get; set; }
        }

        public class Billing
        {
            [JsonPropertyName("billingFirstName")]
            public string BillingFirstName { get; set; }

            [JsonPropertyName("billingLastName")]
            public string BillingLastName { get; set; }

            [JsonPropertyName("billingCompany")]
            public string BillingCompany { get; set; }

            [JsonPropertyName("billingAddress1")]
            public string BillingAddress1 { get; set; }

            [JsonPropertyName("billingAddress2")]
            public string? BillingAddress2 { get; set; }

            [JsonPropertyName("billingCity")]
            public string BillingCity { get; set; }

            [JsonPropertyName("billingState")]
            public string BillingState { get; set; }

            [JsonPropertyName("billingZip")]
            public string BillingZip { get; set; }

            [JsonPropertyName("billingCountry")]
            public string BillingCountry { get; set; }

            [JsonPropertyName("billingPhone")]
            public string BillingPhone { get; set; }

            [JsonPropertyName("billingEmail")]
            public string BillingEmail { get; set; }

            [JsonPropertyName("billingFax")]
            public string? BillingFax { get; set; }
        }

        public class Shipping
        {
            [JsonPropertyName("shippingFirstName")]
            public string ShippingFirstName { get; set; }

            [JsonPropertyName("shippingLastName")]
            public string ShippingLastName { get; set; }

            [JsonPropertyName("shippingAddress1")]
            public string ShippingAddress1 { get; set; }

            [JsonPropertyName("shippingAddress2")]
            public string? ShippingAddress2 { get; set; }

            [JsonPropertyName("shippingCity")]
            public string ShippingCity { get; set; }

            [JsonPropertyName("shippingState")]
            public string ShippingState { get; set; }

            [JsonPropertyName("shippingZip")]
            public string ShippingZip { get; set; }

            [JsonPropertyName("shippingCountry")]
            public string ShippingCountry { get; set; }

            [JsonPropertyName("shippingPhone")]
            public string ShippingPhone { get; set; }

            [JsonPropertyName("shippingFax")]
            public string? ShippingFax { get; set; }

            [JsonPropertyName("shippingEmail")]
            public string ShippingEmail { get; set; }

            [JsonPropertyName("shipMethod")]
            public string? ShipMethod { get; set; }

            [JsonPropertyName("shipMethodRef")]
            public string? ShipMethodRef { get; set; }
         
            [JsonPropertyName("shippingCompanyName")]
            public string? ShippingCompanyName { get; set; }
        }

        public class LineItem
        {
            [JsonPropertyName("lineItemId")]
            public int LineItemId { get; set; }

            [JsonPropertyName("isInternal")]
            public int IsInternal { get; set; }

            [JsonPropertyName("inventoryId")]
            public int InventoryId { get; set; }

            [JsonPropertyName("sku")]
            public string Sku { get; set; }

            [JsonPropertyName("lineDescription")]
            public string LineDescription { get; set; }

            [JsonPropertyName("qtyRequested")]
            public int QtyRequested { get; set; }

            [JsonPropertyName("qtyShipped")]
            public int QtyShipped { get; set; }

            [JsonPropertyName("qtyOnHand")]
            public int QtyOnHand { get; set; }

            [JsonPropertyName("quantityBackordered")]
            public int QuantityBackordered { get; set; }

            [JsonPropertyName("unitPrice")]
            public decimal UnitPrice { get; set; }

            [JsonPropertyName("lineDiscount")]
            public decimal LineDiscount { get; set; }

            [JsonPropertyName("extendedPrice")]
            public decimal ExtendedPrice { get; set; }

            [JsonPropertyName("color")]
            public string Color { get; set; }

            [JsonPropertyName("size")]
            public string Size { get; set; }

            [JsonPropertyName("isKitItem")]
            public int IsKitItem { get; set; }
        }

        public class OrderEvent
        {
            [JsonPropertyName("eventId")]
            public int EventId { get; set; }

            [JsonPropertyName("eventType")]
            public int EventType { get; set; }

            [JsonPropertyName("eventMessage")]
            public string EventMessage { get; set; }

            [JsonPropertyName("eventStamp")]
            public string EventStamp { get; set; }

            [JsonPropertyName("creator")]
            public string Creator { get; set; }
        }

        public class PackageShipment
        {
            [JsonPropertyName("shippedDate")]
            public string? ShippedDate { get; set; }

            [JsonPropertyName("carrier")]
            public string? Carrier { get; set; }

            [JsonPropertyName("trackingNo")]
            public string? TrackingNo { get; set; }

            [JsonPropertyName("weight")]
            public decimal? Weight { get; set; }

            [JsonPropertyName("rate")]
            public decimal? Rate { get; set; }

            [JsonPropertyName("declaredValue")]
            public bool? DeclaredValue { get; set; }

            [JsonPropertyName("avsOveride")]
            public bool? AVSOveride { get; set; }

            [JsonPropertyName("aesItn")]
            public string? AESItn { get; set; }

            [JsonPropertyName("requestSaturdayDelivery")]
            public bool? RequestSaturdayDelivery { get; set; }

            [JsonPropertyName("requestSignatureConfirmation")]
            public bool? RequestSignatureConfirmation { get; set; }
        }
    }
}
