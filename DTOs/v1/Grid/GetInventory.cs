namespace ClientPortal_API.DTOs.v1
{
    public partial class GridDTO
    {
        public class GetInventory
        {
            public int Id { get; set; }
            public string? Sku { get; set; }
            public string? Title { get; set; }
            public int Available { get; set; }
            public int BackOrdered { get; set; }
            public decimal? Price { get; set; }
            public string? Supplier { get; set; }
        }
    }
}
