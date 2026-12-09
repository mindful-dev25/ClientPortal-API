using ClientPortal_API.DTOs.v1.Inventory;

namespace ClientPortal_API.Services.v1.Inventory
{
    public interface IInventoryService
    {
        Task<InventoryDTO.GetInventory> GetInventoryById(int inventoryId);
        Task DeactivateInventoryById(int inventoryId);
    }
}
