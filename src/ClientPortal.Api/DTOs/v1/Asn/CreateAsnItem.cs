using System.ComponentModel.DataAnnotations;

namespace ClientPortal_API.DTOs.v1.Asn
{
    public partial class AsnDTO
    {
        public class CreateAsnItem
        {
            [Required]
            public string sku { get; set; }
            public string? title { get; set; }
            [Required]
            public int unit { get; set; }
            public string? description { get; set; }
        }
    }
}
