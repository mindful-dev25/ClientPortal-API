namespace ClientPortal_API.DTOs.v1.Asn
{
    public partial class AsnDTO
    {
        public class GetAsn
        {
            public int ClientFKey { get; set; }
            public int ASNId { get; set; }
            public string ASNReference { get; set; }
            public string ASNStatus { get; set; }
            public string ShipperName { get; set; }
            public DateTime ExpectedDate { get; set; }
            public bool HasBlind { get; set; }
            public bool IsAutorelease { get; set; }
            public int CartonCount { get; set; }
            public int PalletCount { get; set; }
            public string ClientRef { get; set; }
            public string ClientPo { get; set; }
            public DateTime CreatedDate { get; set; }
            public string Facility { get; set; }
            public string Carrier { get; set; }
            public string Notes { get; set; }
            public string CreatedBy { get; set; }
            public bool HasOwdLabels { get; set; }
            public List<AsnItem> items { get; set; }
            public List<AsnReceive> receives { get; set; }
        }
        public class AsnItem
        {
            public int Id { get; set; }
            public string? Description { get; set; }
            public string SKU { get; set; }
            public string Title { get; set; }
            public int InventoryId { get; set; }
            public int Expected { get; set; }
            public int Received { get; set; }
        }

        public class AsnReceive
        {
            public string ReceiveDate { get; set; }
            public int ReceiveMin { get; set; }
            public string ReceiveBy { get; set; }
            public int ReceiveCartons { get; set; }
            public int ReceivePallets { get; set; }
            public string ReceiveNotes { get; set; }
        }
    }
}
