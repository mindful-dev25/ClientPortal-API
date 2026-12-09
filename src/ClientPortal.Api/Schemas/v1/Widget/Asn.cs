using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ClientPortal_API.Schemas.v1
{
    public partial class Widget
    {
        [Keyless]
        public class Asn
        {
            [Column("client_id")]
            public int ClientId { get; set; }
            [Column("asn_status")]
            public string? AsnStatus { get; set; }
            [Column("asn_count")]
            public int AsnCount { get; set; } = 0;
        }
    }
}
