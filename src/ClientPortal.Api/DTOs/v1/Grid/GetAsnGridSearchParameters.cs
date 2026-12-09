using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using static ClientPortal_API.DTOs.v1.Grid.GridDTO;

namespace ClientPortal_API.DTOs.v1
{
    public partial class GridDTO
    {
        private static readonly IEnumerable<string> allowedAsnSortByFields = new List<string> { "id", "status", "clientReference", "clientPurchaseOrder", "internalReference", "shipperName", "expectedDate", "stockRelease", "lastReceivedDate", "pendingReceiveCount", "skuCount" };
        private static readonly IEnumerable<string> allowedAsnSortDirectionFields = new List<string> { "ASC", "DESC", "asc", "desc" };

        public class GetAsnGridSearchParameters : GridSearchParameters
        {
            [FromQuery(Name = "status")]
            [JsonPropertyName("status")]
            [Range(0, 4, ErrorMessage = "Please provide a valid status")]
            public int? Status { get; set; }

            [FromQuery(Name = "clientReference")]
            [JsonPropertyName("clientReference")]
            public string? ClientReference { get; set; }

            [FromQuery(Name = "clientPo")]
            [JsonPropertyName("clientPo")]
            public string? ClientPo { get; set; }

            [FromQuery(Name = "internalReference")]
            [JsonPropertyName("internalReference")]
            public int? InternalReference { get; set; }

            [FromQuery(Name = "shipperName")]
            [JsonPropertyName("shipperName")]
            public string? ShipperName { get; set; }

            [FromQuery(Name = "expectedDate")]
            [JsonPropertyName("expectedDate")]
            public DateTime? ExpectedDate { get; set; }

            [FromQuery(Name = "sku")]
            [JsonPropertyName("sku")]
            public string? Sku { get; set; }

            [FromQuery(Name = "itemTitle")]
            [JsonPropertyName("itemTitle")]
            public string? ItemTitle { get; set; }

            [FromQuery(Name = "notes")]
            [JsonPropertyName("notes")]
            public string? Notes { get; set; }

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

                if (Status.HasValue)
                    parameters.Add($"{Status.Value}");
                else
                    parameters.Add("Status");

                if (!string.IsNullOrWhiteSpace(ClientReference))
                    parameters.Add($"{ClientReference}");
                else
                    parameters.Add("ClientReference");

                if (!string.IsNullOrWhiteSpace(ClientPo))
                    parameters.Add($"{ClientPo}");
                else
                    parameters.Add("ClientPo");

                if (!InternalReference.HasValue)
                    parameters.Add($"{InternalReference}");
                else
                    parameters.Add("InternalReference");
                
                if (!string.IsNullOrWhiteSpace(ShipperName))
                    parameters.Add($"{ShipperName}");
                else
                    parameters.Add("ShipperName");

                if (ExpectedDate.HasValue)
                    parameters.Add($"{ExpectedDate}");
                else
                    parameters.Add("ExpectedDate");

                if (!string.IsNullOrWhiteSpace(Sku))
                    parameters.Add($"{Sku}");
                else
                    parameters.Add("Sku");

                if (!string.IsNullOrWhiteSpace(ItemTitle))
                    parameters.Add($"{ItemTitle}");
                else
                    parameters.Add("ItemTitle");

                if (!string.IsNullOrWhiteSpace(Notes))
                    parameters.Add($"{Notes}");
                else
                    parameters.Add("Notes");

                if (!string.IsNullOrWhiteSpace(SortBy))
                    parameters.Add($"{SortBy}");
                else
                    parameters.Add("SortBy");

                if (!string.IsNullOrWhiteSpace(SortDirection))
                    parameters.Add($"{SortDirection}");
                else
                    parameters.Add("SortDirection");

                if (!string.IsNullOrWhiteSpace(Facility))
                    parameters.Add($"{Facility}");
                else
                    parameters.Add("Facility");

                result = string.Join("_", parameters);

                return result;
            }

            public override IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
            {
                // Validate Data Source Types
                if (!allowedAsnSortByFields.Contains(SortBy) && !SortBy.IsNullOrEmpty())
                {
                    yield return new ValidationResult($"You have provided an invalid *sortBy value");
                }

                // Validate Data Source Types
                if (!allowedAsnSortDirectionFields.Contains(SortDirection) && !SortDirection.IsNullOrEmpty())
                {
                    yield return new ValidationResult($"You have provided an invalid *sortDirection value");
                }
            }
        }
    }
}