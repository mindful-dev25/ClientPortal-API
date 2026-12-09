using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ClientPortal_API.Schemas.v1
{
    public partial class Widget
    {
        [Keyless]
        public class TodaysOrders
        {
            [Column("client_id")]
            public int ClientId { get; set; }

            [Column("order_status")]
            public string? OrderStatus { get; set; }

            [Column("order_count")]
            public int OrderCount { get; set; }

            [Column("order_date")]
            public string? OrderDate { get; set; }
        }
    }
}
