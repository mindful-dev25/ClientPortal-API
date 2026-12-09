using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ClientPortal_API.DTOs.v1.Order
{
    public partial class UpdateOrderDTO
    {
        public class UpdateOrderResponse
        {
            [JsonPropertyName("success")]
            public string Success { get; set; }

            [JsonPropertyName("message")]
            public string Message { get; set; }
        }
        
        public class UpdateOrder : IValidatableObject
        {
            [Required(ErrorMessage = "The Carrier is a required field.")]
            [JsonPropertyName("carrier")]
            public string Carrier { get; set; }

            [Required(ErrorMessage = "The Carrier Reference is a required field.")]
            [JsonPropertyName("carrierReferenceNumber")]
            public string CarrierReferenceNumber { get; set; }

            [JsonPropertyName("shipPaymentType")]
            public string ShipPaymentType { get; set; }

            [JsonPropertyName("declaredValue")]
            public decimal? DeclaredValue { get; set; }

            [JsonPropertyName("aesItn")]
            public string? AESItn { get; set; }

            [JsonPropertyName("dutyAndTaxes")]
            public decimal? DutyAndTaxes { get; set; }

            [JsonPropertyName("requestSaturdayDelivery")]
            public bool? RequestSaturdayDelivery { get; set; }

            [JsonPropertyName("requestSignatureConfirmation")]
            public bool? RequestSignatureConfirmation { get; set; }

            [JsonPropertyName("avsOveride")]
            public bool avsOveride { get; set; }

            [JsonPropertyName("shipAccount")]
            public string? ShipAccount { get; set; }

            [JsonPropertyName("billing")]
            public UpdateOrderDTO.Billing? billing { get; set; }

            [JsonPropertyName("shipping")]
            public UpdateOrderDTO.Shipping? shipping { get; set; }
            public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
            {
                // dbo.p_portal_order_update declares @declaredValue INT, so cents would be silently dropped
                // (plan B2). Reject them until the procedure and column take decimals.
                if (DeclaredValue is decimal declaredValue && declaredValue != decimal.Truncate(declaredValue))
                {
                    yield return new ValidationResult(
                        "The Declared Value must be a whole number.",
                        new[] { nameof(DeclaredValue) });
                }
            }
        }
        
        public class Billing
        {
            [JsonPropertyName("billingFirstName")]
            public string BillingFirstName { get; set; }

            [JsonPropertyName("billingLastName")]
            public string BillingLastName { get; set; }

            [JsonPropertyName("billingCompany")]
            public string? BillingCompany { get; set; }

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
            public string? BillingPhone { get; set; }

            [JsonPropertyName("billingEmail")]
            public string? BillingEmail { get; set; }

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
            public string? ShippingPhone { get; set; }

            [JsonPropertyName("shippingEmail")]
            public string? ShippingEmail { get; set; }
         
            [JsonPropertyName("shippingCompanyName")]
            public string? ShippingCompanyName { get; set; }
        }

        public class VoidOrder
        {
            [JsonPropertyName("orderId")]
            public int OrderId { get; set; }
            [JsonPropertyName("authCode")]
            public string AuthCode { get; set; }
        }
        
        public class HoldOrder
        {
            [JsonPropertyName("orderId")]
            public int OrderId { get; set; }
            
            [JsonPropertyName("authCode")]
            public string AuthCode { get; set; }
        }

        public class UpdateLineItems
        {
            
            [JsonPropertyName("lineItems")]
            public List<LineItemDTO> LineItems { get; set; }
            
            [JsonPropertyName("orderId")]
            public string OrderId { get; set; }
            
        }

        public class LineItemDTO
        {
            [JsonPropertyName("part_reference")]
            public string PartReference { get; set; }
            
            [JsonPropertyName("description")]
            public string? Description { get; set; }
            
            [JsonPropertyName("requested")]
            public string Requested { get; set; }
            
            [JsonPropertyName("cost")]
            public string Cost { get; set; }
            
            [JsonPropertyName("backordered")]
            public string Backordered { get; set; }
            
            [JsonPropertyName("line_number")]
            public string LineNumber { get; set; }
        }
    }
}
