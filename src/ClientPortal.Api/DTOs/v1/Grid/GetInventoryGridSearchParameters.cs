using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using static ClientPortal_API.DTOs.v1.Grid.GridDTO;

namespace ClientPortal_API.DTOs.v1
{
    public partial class GridDTO
    {
        private static readonly IEnumerable<string> allowedInvSortByFields = new List<string> { "id", "sku", "title", "available", "backOrdered", "price", "supplier" };
        private static readonly IEnumerable<string> allowedInvSortDirectionFields = new List<string> { "ASC", "DESC", "asc", "desc" };
        public class GetInventoryGridSearchParameters : GridSearchParameters
        {
            [FromQuery(Name = "sku")]
            [JsonPropertyName("sku")]
            public string? Sku { get; set; }

            [FromQuery(Name = "title")]
            [JsonPropertyName("title")]
            public string? Title { get; set; }

            [FromQuery(Name = "supplierName")]
            [JsonPropertyName("supplierName")]
            public string? SupplierName { get; set; }

            [FromQuery(Name = "inventoryId")]
            [JsonPropertyName("inventoryId")]
            public int? InventoryId { get; set; }

            [FromQuery(Name = "inactive")]
            [JsonPropertyName("inactive")]
            public bool? Inactive { get; set; }

            [FromQuery(Name = "backOrdered")]
            [JsonPropertyName("backOrdered")]
            public bool? BackOrdered { get; set; }

            [FromQuery(Name = "hasCaseQty")]
            [JsonPropertyName("hasCaseQty")]
            public bool? HasCaseQty { get; set; }

            [FromQuery(Name = "count")]
            [JsonPropertyName("count")]
            public int? Count { get; set; }

            [FromQuery(Name = "countOperator")]
            [JsonPropertyName("countOperator")]
            public string? CountOperator { get; set; }

            [FromQuery(Name = "outOfStock")]
            [JsonPropertyName("outOfStock")]
            public bool? OutOfStock { get; set; }

            [FromQuery(Name = "lowInventory")]
            [JsonPropertyName("lowInventory")]
            public bool? LowInventory { get; set; }

            [FromQuery(Name = "damaged")]
            [JsonPropertyName("damaged")]
            public bool? Damaged { get; set; }

            public string GetCacheUinqueString()
            {
                var result = "";

                var parameters = new List<string>
                {
                    $"{PageNumber}",
                    $"{PageSize}"
                };

                if (!string.IsNullOrWhiteSpace(Sku))
                    parameters.Add($"{Sku}");
                else
                    parameters.Add("Sku");

                if (!string.IsNullOrWhiteSpace(Title))
                    parameters.Add($"{Title}");
                else
                    parameters.Add("Title");

                if (!string.IsNullOrWhiteSpace(SupplierName))
                    parameters.Add($"{SupplierName}");
                else
                    parameters.Add("SupplierName");

                if (InventoryId.HasValue)
                    parameters.Add($"{InventoryId.Value}");
                else
                    parameters.Add("InventoryId");

                if (Inactive.HasValue)
                    parameters.Add($"{Inactive.Value}");
                else
                    parameters.Add("IsActive");

                if (!string.IsNullOrWhiteSpace(SortBy))
                    parameters.Add($"{SortBy}");
                else
                    parameters.Add("SortBy");

                if (!string.IsNullOrWhiteSpace(SortDirection))
                    parameters.Add($"{SortDirection}");
                else
                    parameters.Add("SortDirection");

                if (HasCaseQty.HasValue)
                    parameters.Add($"{HasCaseQty}");
                else
                    parameters.Add("HasCaseQty");

                if (BackOrdered.HasValue)
                    parameters.Add($"{BackOrdered}");
                else
                    parameters.Add("BackOrdered");

                if (Count.HasValue)
                    parameters.Add($"{Count}");
                else
                    parameters.Add("Count");

                if (!string.IsNullOrWhiteSpace(CountOperator))
                    parameters.Add($"{CountOperator}");
                else
                    parameters.Add("CountOperator");

                if (OutOfStock.HasValue)
                    parameters.Add($"{OutOfStock}");
                else
                    parameters.Add("OutOfStock");

                if (LowInventory.HasValue)
                    parameters.Add($"{LowInventory}");
                else
                    parameters.Add("LowInventory");

                if (Damaged.HasValue)
                    parameters.Add($"{Damaged}");
                else
                    parameters.Add("Damaged");

                result = string.Join("_", parameters);

                return result;
            }

            public override IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
            {
                // Validate Data Source Types
                if (!allowedInvSortByFields.Contains(SortBy) && !SortBy.IsNullOrEmpty())
                {
                    yield return new ValidationResult($"You have provided an invalid *sortBy value");
                }

                // Validate Data Source Types
                if (!allowedInvSortDirectionFields.Contains(SortDirection) && !SortDirection.IsNullOrEmpty())
                {
                    yield return new ValidationResult($"You have provided an invalid *sortDirection value");
                }
            }
        }
    }
}