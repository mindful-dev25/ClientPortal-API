using ClientPortal_API.DTOs.v1.Order;

namespace ClientPortal_API.Services.v1.Orders.XMLService
{
    public interface IXmlOrderService
    {
        Task<string> HoldOrder(string clientId, string authCode, int orderId);
        Task<string> VoidOrder(string clientId, string authCode, int orderId);
        Task<string> UpdateLineItems(string clientId, string authCode, int clientOrderId, List<UpdateOrderDTO.LineItemDTO> lineItems);
    }
}
