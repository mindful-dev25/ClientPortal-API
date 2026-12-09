using System.Collections;
using System.Reflection;
using System.Text.Json;
using ClientPortal_API.DTOs.v1;
using ClientPortal_API.DTOs.v1.Asn;
using ClientPortal_API.DTOs.v1.Inventory;
using ClientPortal_API.DTOs.v1.Order;
using ClientPortal_API.Mappings.v1;
using ClientPortal_API.Schemas.v1;
using AutoMapperConfiguration = AutoMapper.MapperConfiguration;
using IAutoMapper = AutoMapper.IMapper;

namespace ClientPortal.IntegrationTests.Unit;

/// <summary>
/// Phase 2 replaced AutoMapper 12 with the explicit methods in <see cref="SchemaMappings"/>.
/// These tests run AutoMapper (with the maps the API used to configure) next to the new methods and
/// require identical JSON output, for a fully populated source, an empty one, and null.
/// Remove AutoMapper and this file once each feature has its own mapping tests (Phase 4).
/// </summary>
public sealed class MappingEquivalenceTests
{
    private static readonly IAutoMapper ReferenceMapper = new AutoMapperConfiguration(cfg =>
    {
        cfg.CreateMap<OrderSchema.Order, OrderDTO.GetOrder>();
        cfg.CreateMap<OrderSchema.OrderEvent, OrderDTO.OrderEvent>();
        cfg.CreateMap<OrderSchema.LineItem, OrderDTO.LineItem>();
        cfg.CreateMap<OrderSchema.Shipping, OrderDTO.Shipping>();
        cfg.CreateMap<OrderSchema.Billing, OrderDTO.Billing>();
        cfg.CreateMap<OrderSchema.PackageShipment, OrderDTO.PackageShipment>();
        cfg.CreateMap<AsnSchema.Asn, AsnDTO.GetAsn>();
        cfg.CreateMap<AsnSchema.AsnItem, AsnDTO.AsnItem>();
        cfg.CreateMap<AsnSchema.AsnReceive, AsnDTO.AsnReceive>();
        cfg.CreateMap<InventorySchema.Inventory, InventoryDTO.GetInventory>();
        cfg.CreateMap<InventorySchema.AvailableStockLevels, InventoryDTO.AvailableStockLevels>();
        cfg.CreateMap<InventorySchema.KitComponents, InventoryDTO.KitComponents>();
        cfg.CreateMap<InventorySchema.PackagingInstructions, InventoryDTO.PackagingInstructions>();
        cfg.CreateMap<UpdateOrderSchema.UpdateOrder, UpdateOrderDTO.UpdateOrderResponse>();
        cfg.CreateMap<Widget.PromisesMet, WidgetDTO.GetPromisesMet>();
        cfg.CreateMap<Widget.Receives, WidgetDTO.GetReceives>();
        cfg.CreateMap<Widget.AverageReturns, WidgetDTO.GetAverageReturns>();
        cfg.CreateMap<Widget.AverageUnitsReturned, WidgetDTO.GetAverageUnitsReturned>();
        cfg.CreateMap<Widget.TopReturnedItems, WidgetDTO.GetTopReturnedItems>();
    }).CreateMapper();

    [Fact] public void Order() => AssertSameAsAutoMapper<OrderSchema.Order, OrderDTO.GetOrder>(s => s.ToDto());
    [Fact] public void Order_event() => AssertSameAsAutoMapper<OrderSchema.OrderEvent, OrderDTO.OrderEvent>(s => s.ToDto());
    [Fact] public void Order_line_item() => AssertSameAsAutoMapper<OrderSchema.LineItem, OrderDTO.LineItem>(s => s.ToDto());
    [Fact] public void Order_shipping() => AssertSameAsAutoMapper<OrderSchema.Shipping, OrderDTO.Shipping>(s => s.ToDto());
    [Fact] public void Order_billing() => AssertSameAsAutoMapper<OrderSchema.Billing, OrderDTO.Billing>(s => s.ToDto());
    [Fact] public void Order_package_shipment() => AssertSameAsAutoMapper<OrderSchema.PackageShipment, OrderDTO.PackageShipment>(s => s.ToDto());
    [Fact] public void Asn() => AssertSameAsAutoMapper<AsnSchema.Asn, AsnDTO.GetAsn>(s => s.ToDto());
    [Fact] public void Asn_item() => AssertSameAsAutoMapper<AsnSchema.AsnItem, AsnDTO.AsnItem>(s => s.ToDto());
    [Fact] public void Asn_receive() => AssertSameAsAutoMapper<AsnSchema.AsnReceive, AsnDTO.AsnReceive>(s => s.ToDto());
    [Fact] public void Inventory() => AssertSameAsAutoMapper<InventorySchema.Inventory, InventoryDTO.GetInventory>(s => s.ToDto());
    [Fact] public void Inventory_stock_levels() => AssertSameAsAutoMapper<InventorySchema.AvailableStockLevels, InventoryDTO.AvailableStockLevels>(s => s.ToDto());
    [Fact] public void Inventory_kit_components() => AssertSameAsAutoMapper<InventorySchema.KitComponents, InventoryDTO.KitComponents>(s => s.ToDto());
    [Fact] public void Inventory_packaging_instructions() => AssertSameAsAutoMapper<InventorySchema.PackagingInstructions, InventoryDTO.PackagingInstructions>(s => s.ToDto());
    [Fact] public void Order_update_response() => AssertSameAsAutoMapper<UpdateOrderSchema.UpdateOrder, UpdateOrderDTO.UpdateOrderResponse>(s => s.ToDto());
    [Fact] public void Widget_promises_met() => AssertSameAsAutoMapper<Widget.PromisesMet, WidgetDTO.GetPromisesMet>(s => s.ToDto());
    [Fact] public void Widget_receives() => AssertSameAsAutoMapper<Widget.Receives, WidgetDTO.GetReceives>(s => s.ToDto());
    [Fact] public void Widget_average_returns() => AssertSameAsAutoMapper<Widget.AverageReturns, WidgetDTO.GetAverageReturns>(s => s.ToDto());
    [Fact] public void Widget_average_units_returned() => AssertSameAsAutoMapper<Widget.AverageUnitsReturned, WidgetDTO.GetAverageUnitsReturned>(s => s.ToDto());
    [Fact] public void Widget_top_returned_items() => AssertSameAsAutoMapper<Widget.TopReturnedItems, WidgetDTO.GetTopReturnedItems>(s => s.ToDto());

    private static void AssertSameAsAutoMapper<TSource, TDestination>(Func<TSource?, TDestination?> map)
        where TSource : class, new()
        where TDestination : class
    {
        Assert.Null(map(null));
        Assert.Null(ReferenceMapper.Map<TDestination?>(null));

        foreach (var (name, source) in new[] { ("populated", SampleData.Populated<TSource>()), ("empty", new TSource()) })
        {
            var expected = JsonSerializer.Serialize(ReferenceMapper.Map<TDestination>(source));
            var actual = JsonSerializer.Serialize(map(source));

            Assert.True(expected == actual, $"{typeof(TSource).Name} ({name}) differs.\nAutoMapper: {expected}\nNew:        {actual}");
        }
    }

    /// <summary>Fills every settable property with a distinct, non-default value (strings are numeric).</summary>
    private static class SampleData
    {
        public static T Populated<T>() where T : class, new()
        {
            var counter = 0;
            return (T)Create(typeof(T), ref counter, depth: 0)!;
        }

        private static object? Create(Type type, ref int counter, int depth)
        {
            var underlying = Nullable.GetUnderlyingType(type) ?? type;
            counter++;

            if (underlying == typeof(string)) return counter.ToString();
            if (underlying == typeof(int)) return counter;
            if (underlying == typeof(long)) return (long)counter;
            if (underlying == typeof(short)) return (short)counter;
            if (underlying == typeof(decimal)) return counter + 0.5m;
            if (underlying == typeof(double)) return counter + 0.25;
            if (underlying == typeof(float)) return counter + 0.25f;
            if (underlying == typeof(bool)) return true;
            if (underlying == typeof(DateTime)) return new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddDays(counter);
            if (underlying == typeof(Guid)) return new Guid(counter, 0, 0, new byte[8]);
            if (underlying.IsEnum) return Enum.GetValues(underlying).Cast<object>().Last();
            if (depth > 3) return null;

            if (underlying.IsGenericType && underlying.GetGenericTypeDefinition() == typeof(List<>))
            {
                var list = (IList)Activator.CreateInstance(underlying)!;
                list.Add(Create(underlying.GetGenericArguments()[0], ref counter, depth + 1));
                list.Add(Create(underlying.GetGenericArguments()[0], ref counter, depth + 1));
                return list;
            }

            if (underlying.IsClass && underlying.GetConstructor(Type.EmptyTypes) is not null)
            {
                var instance = Activator.CreateInstance(underlying)!;
                foreach (var property in underlying.GetProperties(BindingFlags.Public | BindingFlags.Instance))
                {
                    if (property.CanWrite && property.GetIndexParameters().Length == 0)
                    {
                        property.SetValue(instance, Create(property.PropertyType, ref counter, depth + 1));
                    }
                }

                return instance;
            }

            return null;
        }
    }
}
