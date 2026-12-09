using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClientPortal_API.Schemas.v1
{
    public partial class Widget
    {
        [Keyless]
        public class ShippedOrders
        {
            [Column("client_id")]
            public int ClientId { get; set; }
            [Column("order_ship_date")]
            public string ShipDate { get; set; } = default!;
            [Column("order_channel")]
            public string Channel { get; set; } = default!;
            [Column("order_count")]
            public int Total { get; set; } = default!;

        }
    }
}
