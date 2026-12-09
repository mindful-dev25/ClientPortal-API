using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.Json.Serialization;

namespace ClientPortal_API.DTOs.v1.Asn
{
    public partial class AsnDTO
    {
        private static readonly IEnumerable<string> allowedFacilityCodes = new List<string> { "DC1", "DC6", "DC7" };
        public class UpdateAsn : IValidatableObject
        {
            public string? ClientRef { get; set; }
            public string? ClientPo { get; set; }

            [Required(ErrorMessage = "The Shipper Name is a required field.")]
            public string? ShipperName { get; set; }

            [Required(ErrorMessage = "The Expected Date is a required field.")]
            public DateTime? ExpectedDate { get; set; }
            public string? Notes { get; set; }

            [Required(ErrorMessage = "The Carrier is a required field.")]
            public string? Carrier { get; set; }

            [Required(ErrorMessage = "The Carton Count is a required field.")]
            public int? CartonCount { get; set; }

            [Required(ErrorMessage = "The Pallet Count is a required field.")]
            public int? PalletCount { get; set; }
            public bool? IsAutorelease { get; set; }
            public int? Status { get; set; }
            public int? ReceiveCount { get; set; }
            public bool? HasBlind { get; set; }
            public string? FacilityCode { get; set; }
            public string? GroupName { get; set; }
            public bool? HasOwdLabels { get; set; }
            public string? CreatedBy { get; set; }

            public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
            {
                if (ExpectedDate < DateTime.Now)
                {
                    yield return new ValidationResult($"The expected date must be greater than current date");
                }

                // Validate FacilityCodes
                if (!allowedFacilityCodes.Contains(FacilityCode) && !FacilityCode.IsNullOrEmpty())
                {
                    yield return new ValidationResult($"You have provided an invalid *sortDirection value");
                }
            }
        }
    }
}
