using ClientPortal_API.DTOs.v1.Order;

namespace ClientPortal_API.Services.v1.Orders
{
    public interface IOrderService
    {
        Task<OrderDTO.GetOrder> GetOrderById(int orderId);

        Task<string> UnpostOrder(int orderId);
        Task<UpdateOrderDTO.UpdateOrderResponse> UnholdOrder(int orderId, string creator);

        Task<OrderDTO.GetOrderEvent> UpsertOrderEvent(OrderDTO.PostOrderEvent orderEvent);

        Task<OrderDTO.GetOrder> UpdateOrder(int orderId, UpdateOrderDTO.UpdateOrder updateOrder);
    }
}
