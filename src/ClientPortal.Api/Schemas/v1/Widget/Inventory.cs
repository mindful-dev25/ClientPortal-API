using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ClientPortal_API.Schemas.v1
{
    public partial class Widget
    {
        [Keyless]
        public class Inventory
        {
            [Column("client_id")]
            public int ClientId { get; set; } = 0;

            [Column("inventory_status")]
            public string? InventoryStatus { get; set; }

            [Column("inventory_count")]
            public int InventoryCount { get; set; } = 0;
        }
    }
}
