using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Text.Json.Serialization;

namespace ClientPortal_API.DTOs.v1.Inventory
{
    public partial class InventoryDTO
    {
        public class GetInventory
        {
            public int InventoryID { get; set; }
            public int ClientID { get; set; }
            public string? ClientName { get; set; }
            public int isInternal { get; set; }
            public string? SKU { get; set; }
            public string? Supplier { get; set; }
            public string? Title { get; set; }
            public string? Keywords { get; set; }
            public double RetailPrice { get; set; }
            public string? Notes { get; set; }
            public bool IsActive { get; set; }
            public int AlertStockLevel { get; set; }
            public DateTime? Created { get; set; }
            public DateTime? LastModified { get; set; }
            public string? Color { get; set; }
            public string? Size { get; set; }
            public double SupplierCost { get; set; }
            public string? SupplierSKU { get; set; }
            public decimal? Pounds { get; set; }
            public string? CustomsDesc { get; set; }
            public decimal? CustomsValue { get; set; }
            public string? UPSBarcode { get; set; }
            public string? ISBNBarcode { get; set; }
            public int QtyAvailable { get; set; }
            public string? GroupCode { get; set; }
            public string? DefaultFacilityCode { get; set; }
            public int CaseQty { get; set; }
            public bool BulkyPick { get; set; }
            public bool BulkyPack { get; set; }
            public bool OWDDimensions { get; set; }
            public double Length { get; set; }
            public decimal? Width { get; set; }
            public decimal? Height { get; set; }
            public decimal? CubicFeet { get; set; }
            public bool? containsDocumentOnly { get; set; }
            public string? description { get; set; }
            public int? reorderAt { get; set; }
            public string? packURL { get; set; }
            public string? UPC { get; set; }
            public string? HSCode { get; set; }                     
            public List<AvailableStockLevels>? AvailableStockLevels { get; set; }        
            public int? IsAutoInventory { get; set; }         
            public int? ScanRequired { get; set; }
            public int? IsInsert { get; set; }
            public int? TrackLots { get; set; }
            public int? ShipSystemWeight { get; set; }
            public List<PackagingInstructions>? PackingInstructions { get; set; }
            public string? AdditionalIDs { get; set; }
            public string? ImageURL { get; set; }
            public List<KitComponents>? KitComponents { get; set; }
        }

        public class AvailableStockLevels
        {
            public string? Facility { get; set; }
            public int? UnitsAvailable { get; set; }
        }

        public class PackagingInstructions
        {
            public string? PackingInstructions { get; set; }
        }

        public class KitComponents
        {
            public string? ComponentSKU { get; set; }
            public int? Qty { get; set; }
        }
    }
}
