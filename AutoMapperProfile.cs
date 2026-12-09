
using AutoMapper;
using ClientPortal_API.Schemas.v1;
using ClientPortal_API.DTOs.v1;
using ClientPortal_API.DTOs.v1.Order;
using ClientPortal_API.DTOs.v1.Asn;
using ClientPortal_API.DTOs.v1.Inventory;
using ClientPortal_API.DTOs.v1.ShipMethodList;

namespace ClientPortal_API
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Widget.Asn, WidgetDTO.GetAsn>();
            CreateMap<Widget.AverageReturns, WidgetDTO.GetAverageReturns>();
            CreateMap<Widget.AverageUnitsReturned, WidgetDTO.GetAverageUnitsReturned>();
            CreateMap<Widget.Inventory, WidgetDTO.GetInventory>();
            CreateMap<Widget.PromisesMet, WidgetDTO.GetPromisesMet>();
            CreateMap<Widget.Receives, WidgetDTO.GetReceives>();
            CreateMap<Widget.ReturnedOrders, WidgetDTO.GetReturnedOrders>();
            CreateMap<Widget.ReturnedUnits, WidgetDTO.GetReturnedUnits>();
            CreateMap<Widget.SalesOrdersByChannel, WidgetDTO.GetSalesOrdersByChannel>();
            CreateMap<Widget.SalesOrdersByShipMethod, WidgetDTO.GetSalesOrdersByShipMethod>();
            CreateMap<Widget.ShippedOrders, WidgetDTO.GetShippedOrders>();
            CreateMap<Widget.TodaysOrders, WidgetDTO.GetTodaysOrders>();
            CreateMap<Widget.TopReturnedItems, WidgetDTO.GetTopReturnedItems>();
            CreateMap<Widget.TopSellingItems, WidgetDTO.GetTopSellingItems>();
            CreateMap<Grid.Asn, GridDTO.GetAsn>();
            CreateMap<Grid.Order, GridDTO.GetOrder>();
            CreateMap<Grid.Inventory, GridDTO.GetInventory>();

            CreateMap<OrderSchema.Order, OrderDTO.GetOrder>();
            CreateMap<OrderSchema.OrderEvent, OrderDTO.OrderEvent>();
            CreateMap<OrderSchema.LineItem, OrderDTO.LineItem>();
            CreateMap<OrderSchema.Shipping, OrderDTO.Shipping>();
            CreateMap<OrderSchema.Billing, OrderDTO.Billing>();
            CreateMap<OrderSchema.PackageShipment, OrderDTO.PackageShipment>();
            CreateMap<AsnSchema.Asn, AsnDTO.GetAsn>();
            CreateMap<AsnSchema.AsnItem, AsnDTO.AsnItem>();
            CreateMap<AsnSchema.AsnReceive, AsnDTO.AsnReceive>();
            CreateMap<InventorySchema.Inventory, InventoryDTO.GetInventory>();
            CreateMap<ShipMethodSchema.ShipMethodList, ShipMethodListDTO.GetShipMethodList>();
            CreateMap<InventorySchema.AvailableStockLevels, InventoryDTO.AvailableStockLevels>();
            CreateMap<InventorySchema.KitComponents, InventoryDTO.KitComponents>();
            CreateMap<InventorySchema.PackagingInstructions, InventoryDTO.PackagingInstructions>();
            CreateMap<UpdateOrderSchema.UpdateOrder, UpdateOrderDTO.UpdateOrderResponse>();
        }
    }
}
