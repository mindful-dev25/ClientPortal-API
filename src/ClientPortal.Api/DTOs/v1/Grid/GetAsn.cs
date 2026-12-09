namespace ClientPortal_API.DTOs.v1
{
    public partial class GridDTO
    {
        public class GetAsn
        {
            public int Id { get; set; }
            public string? Status { get; set; }
            public string? ClientReference { get; set; }
            public string? ClientPurchaseOrder { get; set; }
            public int InternalReference { get; set; }
            public string? ShipperName { get; set; }
            public string? StockRelease { get; set; }
            public DateTime ExpectedDate { get; set; }
            public DateTime? LastReceivedDate { get; set; }
            public int PendingReceiveCount { get; set; }
            public int SkuCount { get; set; }
            public int ClientId { get; set; }
        }
    }
}
