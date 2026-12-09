using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ClientPortal_API.Schemas.v1
{
    public partial class Widget
    {
        [Keyless]
        public class TopSellingItems
        {
            [Column("client_id")]
            public int ClientId { get; set; } = default!;

            [Column("inventory_num")]
            public string? InventoryNum { get; set; }

            [Column("inventory_count")]
            public int InventoryCount { get; set; } = default!;
        }
    }
}
