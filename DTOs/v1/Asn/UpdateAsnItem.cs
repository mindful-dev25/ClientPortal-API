namespace ClientPortal_API.DTOs.v1.Asn
{
    public partial class AsnDTO
    {
        public class UpdateAsnItem
        {
            public string? sku { get; set; }
            public string? title { get; set; }
            public string? description { get; set; }
            public int? unit { get; set; }
        }
    }
}
