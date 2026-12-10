using ClientPortal.Infrastructure.Persistence.Views;
using Microsoft.EntityFrameworkCore;

namespace ClientPortal.Infrastructure.Persistence;

/// <summary>
/// Read-only access to the widget views (moved from the v1 DataContext). Keyless entities, no tracking,
/// no migrations: the views are owned by the database (plan Phase 7).
/// </summary>
internal sealed class WidgetViewsDbContext(DbContextOptions<WidgetViewsDbContext> options) : DbContext(options)
{
    public DbSet<OrderCountByStatusView> OrderCountByStatus => Set<OrderCountByStatusView>();
    public DbSet<OrderShippedCountByChannelView> OrderShippedCountByChannel => Set<OrderShippedCountByChannelView>();
    public DbSet<OrderCountByChannelView> OrderCountByChannel => Set<OrderCountByChannelView>();
    public DbSet<InventoryQtySoldView> InventoryQtySold => Set<InventoryQtySoldView>();
    public DbSet<SalesOrdersByShipMethodView> SalesOrdersByShipMethod => Set<SalesOrdersByShipMethodView>();
    public DbSet<PromisesMetView> PromisesMet => Set<PromisesMetView>();
    public DbSet<AsnCountByStatusView> AsnCountByStatus => Set<AsnCountByStatusView>();
    public DbSet<ReceivesView> Receives => Set<ReceivesView>();
    public DbSet<InventoryCountByStatusView> InventoryCountByStatus => Set<InventoryCountByStatusView>();
    public DbSet<ReturnedOrdersView> ReturnedOrders => Set<ReturnedOrdersView>();
    public DbSet<ReturnedUnitsView> ReturnedUnits => Set<ReturnedUnitsView>();
    public DbSet<AverageReturnsView> AverageReturns => Set<AverageReturnsView>();
    public DbSet<AverageUnitsReturnedView> AverageUnitsReturned => Set<AverageUnitsReturnedView>();
    public DbSet<TopReturnedItemsView> TopReturnedItems => Set<TopReturnedItemsView>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        View<OrderCountByStatusView>(modelBuilder, "v_portal_order_count_by_status");
        View<OrderShippedCountByChannelView>(modelBuilder, "v_portal_order_shipped_count_by_channel");
        View<OrderCountByChannelView>(modelBuilder, "v_portal_order_count_by_channel");
        View<InventoryQtySoldView>(modelBuilder, "v_portal_inventory_qty_sold");
        View<SalesOrdersByShipMethodView>(modelBuilder, "vw_portal_widget_sales_orders_by_ship_method");
        View<PromisesMetView>(modelBuilder, "vw_portal_widget_promises_met");
        View<AsnCountByStatusView>(modelBuilder, "v_portal_asn_by_status");
        View<ReceivesView>(modelBuilder, "vw_portal_widget_receives");
        View<InventoryCountByStatusView>(modelBuilder, "v_portal_inventory_count_by_status");
        View<ReturnedOrdersView>(modelBuilder, "vw_portal_widget_returned_orders");
        View<ReturnedUnitsView>(modelBuilder, "vw_portal_widget_returned_units");
        View<AverageReturnsView>(modelBuilder, "vw_portal_widget_average_returns");
        View<AverageUnitsReturnedView>(modelBuilder, "vw_portal_widget_average_units_returned");
        View<TopReturnedItemsView>(modelBuilder, "vw_portal_widget_top_returned_items");
    }

    private static void View<T>(ModelBuilder modelBuilder, string name)
        where T : class
    {
        modelBuilder.Entity<T>(view =>
        {
            view.HasNoKey();
            view.ToView(name);
        });
    }
}
