using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ClientPortal_API.DTOs.v1.Grid
{

    public partial class GridDTO
    {
        public abstract class GridSearchParameters : IValidatableObject
        {
            [FromQuery(Name = "page")]
            [Required(ErrorMessage = "The Page Number is a required field")]
            public int PageNumber { get; set; }

            [FromQuery(Name = "pageSize")]
            [JsonPropertyName("pageSize")]
            [Required(ErrorMessage = "The Page Size is a required field")]
            [Range(1, 100, ErrorMessage = "Page Size must be between 1 and 100")]
            public int PageSize { get; set; }

            [FromQuery(Name = "sortBy")]
            [JsonPropertyName("sortBy")]
            public string? SortBy { get; set; }

            [FromQuery(Name = "sortDirection")]
            [JsonPropertyName("sortDirection")]
            public string? SortDirection { get; set; }

            public abstract IEnumerable<ValidationResult> Validate(ValidationContext validationContext);
        }
    }
}
