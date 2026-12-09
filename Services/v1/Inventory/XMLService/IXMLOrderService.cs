using ClientPortal_API.DTOs.v1.Inventory;

namespace ClientPortal_API.Services.v1.Inventory.XMLService
{
    public interface IXmlInventoryService
    {
        Task<string> UpdateInventorySKU(string inventoryId, UpdateInventoryDTO.UpdateInventorySku inventory, List<string> fields, string clientId, string authCode);
    }
}
