namespace ClientPortal.Application.Dashboard;

/// <summary>Dashboards: several widgets in one response. Same client check and caching as the widgets.</summary>
public interface IDashboardService
{
    Task<ClientDashboard> GetClientDashboardAsync(int clientId, CancellationToken cancellationToken);

    Task<SalesOrdersDashboard> GetSalesOrdersDashboardAsync(int clientId, CancellationToken cancellationToken);

    Task<AsnInventoryDashboard> GetAsnInventoryDashboardAsync(int clientId, CancellationToken cancellationToken);

    /// <summary>
    /// The returns widgets. <b>Not served yet:</b> v1's <c>GET dashboard/returns/{id}</c> returns the ASN and
    /// inventory dashboard instead (a v1 bug kept so the contract does not change). Switching the route to this
    /// method is a one-line change once the frontend is ready for it.
    /// </summary>
    Task<ReturnsDashboard> GetReturnsDashboardAsync(int clientId, CancellationToken cancellationToken);
}
