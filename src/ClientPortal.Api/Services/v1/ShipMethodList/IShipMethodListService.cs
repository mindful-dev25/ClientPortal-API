using ClientPortal_API.DTOs.v1.ShipMethodList;

namespace ClientPortal_API.Services.v1.ShipMethodList
{
    public interface IShipMethodListService
    {
        Task<List<ShipMethodListDTO.GetShipMethodList>> GetShipMethodListByListName(string listName);
    }
}