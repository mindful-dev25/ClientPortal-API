using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using static ClientPortal_API.DTOs.v1.Grid.GridDTO;

namespace ClientPortal_API.DTOs.v1
{
    public partial class GridDTO
    {
        private static readonly IEnumerable<string> allowedOrderSortByFields = new List<string> { "owdReference", "customerName", "orderReferenceNumber", "orderStatus", "receivedDate", "shipDate", "orderTotal", "notes", "comments" };
        private static readonly IEnumerable<string> allowedOrderSortDirectionFields = new List<string> { "ASC", "DESC", "asc", "desc" };

        public class GetOrderGridSearchParameters : GridSearchParameters
        {
            [FromQuery(Name = "orderRef")]
            [JsonPropertyName("orderRef")]
            public string? OrderReference { get; set; }

            [FromQuery(Name = "isHeld")]
            [JsonPropertyName("isHeld")]
            public bool? IsHeld { get; set; }

            [FromQuery(Name = "isShipped")]
            [JsonPropertyName("isShipped")]
            public bool? IsShipped { get; set; }

            /// <summary>Filter on void orders.</summary>
            [FromQuery(Name = "isVoid")]
            [JsonPropertyName("isVoid")]
            public bool? IsVoid
            {
                get => _isVoid ?? IsVoidLegacy;
                set => _isVoid = value;
            }

            private bool? _isVoid;

            /// <summary>
            /// Deprecated: use <c>isVoid</c>. The void filter used to be bound from <c>isValid</c> (plan B3);
            /// that name is still accepted so existing callers keep working.
            /// </summary>
            [FromQuery(Name = "isValid")]
            [JsonPropertyName("isValid")]
            public bool? IsVoidLegacy { get; set; }

            [FromQuery(Name = "customerName")]
            [JsonPropertyName("customerName")]
            public string? CustomerName { get; set; }

            [FromQuery(Name = "customerEmail")]
            [JsonPropertyName("customerEmail")]
            public string? CustomerEmail { get; set; }

            [FromQuery(Name = "customerState")]
            [JsonPropertyName("customerState")]
            public string? CustomerState { get; set; }

            [FromQuery(Name = "companyName")]
            [JsonPropertyName("companyName")]
            public string? CompanyName{ get; set; }

            [FromQuery(Name = "sku")]
            [JsonPropertyName("sku")]
            public string? Sku { get; set; }

            [FromQuery(Name = "poNumber")]
            [JsonPropertyName("poNumber")]
            public string? PoNumber { get; set; }

            [FromQuery(Name = "groupName")]
            [JsonPropertyName("groupName")]
            public string? GroupName { get; set; }

            [FromQuery(Name = "internalRef")]
            [JsonPropertyName("internalRef")]
            public string? InternalReference { get; set; }

            [FromQuery(Name = "trackingNumber")]
            [JsonPropertyName("trackingNumber")]
            public string? TrackingNumber { get; set; }

            [FromQuery(Name = "createdStartDate")]
            [JsonPropertyName("createdStartDate")]
            public DateTime? CreatedStartDate { get; set; }

            [FromQuery(Name = "createdEndDate")]
            [JsonPropertyName("createdEndDate")]
            public DateTime? CreatedEndDate { get; set; }

            [FromQuery(Name = "shippedStartDate")]
            [JsonPropertyName("shippedStartDate")]
            public DateTime? ShippedStartDate { get; set; }

            [FromQuery(Name = "shippedEndDate")]
            [JsonPropertyName("shippedEndDate")]
            public DateTime? ShippedEndDate { get; set; }

            [FromQuery(Name = "backOrderStatus")]
            [JsonPropertyName("backOrderStatus")]
            public bool? BackOrderStatus { get; set; }

            [FromQuery(Name = "facility")]
            [JsonPropertyName("facility")]
            public string? Facility { get; set; }

            public string GetCacheUinqueString()
            {
                var result = "";

                var parameters = new List<string>
                {
                    $"{PageNumber}",
                    $"{PageSize}"
                };

                if (!string.IsNullOrWhiteSpace(OrderReference))
                    parameters.Add($"{OrderReference}");
                else
                    parameters.Add("OrderReference");

                if (IsHeld.HasValue)
                    parameters.Add($"{IsHeld.Value}");
                else
                    parameters.Add("IsHeld");

                if (IsShipped.HasValue)
                    parameters.Add($"{IsShipped.Value}");
                else
                    parameters.Add("IsShipped");

                if (IsVoid.HasValue)
                    parameters.Add($"{IsVoid.Value}");
                else
                    parameters.Add("IsVoid");

                if (!string.IsNullOrWhiteSpace(CustomerName))
                    parameters.Add($"{CustomerName}");
                else
                    parameters.Add("CustomerName");

                if (!string.IsNullOrWhiteSpace(CustomerEmail))
                    parameters.Add($"{CustomerEmail}");
                else
                    parameters.Add("CustomerEmail");

                if (!string.IsNullOrWhiteSpace(CustomerState))
                    parameters.Add($"{CustomerState}");
                else
                    parameters.Add("CustomerState");

                if (!string.IsNullOrWhiteSpace(CompanyName))
                    parameters.Add($"{CompanyName}");
                else
                    parameters.Add("CompanyName");

                if (!string.IsNullOrWhiteSpace(Sku))
                    parameters.Add($"{Sku}");
                else
                    parameters.Add("Sku");

                if (!string.IsNullOrWhiteSpace(PoNumber))
                    parameters.Add($"{PoNumber}");
                else
                    parameters.Add("PoNumber");

                if (!string.IsNullOrWhiteSpace(GroupName))
                    parameters.Add($"{GroupName}");
                else
                    parameters.Add("GroupName");

                if (!string.IsNullOrWhiteSpace(InternalReference))
                    parameters.Add($"{InternalReference}");
                else
                    parameters.Add("InternalReference");

                if (!string.IsNullOrWhiteSpace(TrackingNumber))
                    parameters.Add($"{TrackingNumber}");
                else
                    parameters.Add("TrackingNumber");

                if (CreatedStartDate.HasValue)
                    parameters.Add($"{CreatedStartDate.Value:yyyy-MM-dd}");
                else
                    parameters.Add("CreatedStartDate");

                if (CreatedEndDate.HasValue)
                    parameters.Add($"{CreatedEndDate.Value:yyyy-MM-dd}");
                else
                    parameters.Add("CreatedEndDate");

                if (ShippedStartDate.HasValue)
                    parameters.Add($"{ShippedStartDate.Value:yyyy-MM-dd}");
                else
                    parameters.Add("ShippedStartDate");

                if (ShippedEndDate.HasValue)
                    parameters.Add($"{ShippedEndDate.Value:yyyy-MM-dd}");
                else
                    parameters.Add("ShippedEndDate");

                if (BackOrderStatus.HasValue)
                    parameters.Add($"{BackOrderStatus.Value}");
                else
                    parameters.Add("BackOrderStatus");

                if (!string.IsNullOrWhiteSpace(Facility))
                    parameters.Add($"{Facility}");
                else
                    parameters.Add("Facility");

                if (!string.IsNullOrWhiteSpace(SortBy))
                    parameters.Add($"{SortBy}");
                else
                    parameters.Add("SortBy");

                if (!string.IsNullOrWhiteSpace(SortDirection))
                    parameters.Add($"{SortDirection}");
                else
                    parameters.Add("SortDirection");

                result = string.Join("_", parameters);

                return result;
            }

            public override IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
            {
                // Validate Data Source Types
                if (!allowedOrderSortByFields.Contains(SortBy) && !SortBy.IsNullOrEmpty())
                {
                    yield return new ValidationResult($"You have provided an invalid *sortBy value");
                }

                // Validate Data Source Types
                if (!allowedOrderSortDirectionFields.Contains(SortDirection) && !SortDirection.IsNullOrEmpty())
                {
                    yield return new ValidationResult($"You have provided an invalid *sortDirection value");
                }
            }
        }
    }
}