using ClientPortal.Api.Common;
using ClientPortal.Application.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClientPortal.Api.Controllers;

/// <summary>Dashboards (several widgets in one response) for one client. The client in the route must be the caller's own (401 otherwise).</summary>
[ApiController]
[Route("api/v1/dashboard")]
[Authorize]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public sealed class DashboardController(IDashboardService dashboards) : ControllerBase
{
    private const string ErrorMessage = "Error retrieving Dashboard.";

    /// <summary>The client home dashboard.</summary>
    /// <param name="clientId">Must be the caller's own client, otherwise 401.</param>
    /// <param name="cancellationToken">Cancelled when the caller disconnects.</param>
    [HttpGet("client/{client_id}")]
    [ErrorCode("CLIENT_DASHBOARD_GET", Message = ErrorMessage, Details = "An error occurred while retrieving Client Dashboard for Client Id: {client_id}")]
    [ProducesResponseType<ClientDashboard>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ClientDashboard>> GetClientDashboard([FromRoute(Name = "client_id")] int clientId, CancellationToken cancellationToken) =>
        Ok(await dashboards.GetClientDashboardAsync(clientId, cancellationToken));

    /// <summary>The sales orders dashboard.</summary>
    /// <param name="clientId">Must be the caller's own client, otherwise 401.</param>
    /// <param name="cancellationToken">Cancelled when the caller disconnects.</param>
    [HttpGet("sales-orders/{client_id}")]
    [ErrorCode("SALES_ORDERS_DASHBOARD_GET", Message = ErrorMessage, Details = "An error occurred while retrieving Sales Orders Dashboard for Client Id: {client_id}")]
    [ProducesResponseType<SalesOrdersDashboard>(StatusCodes.Status200OK)]
    public async Task<ActionResult<SalesOrdersDashboard>> GetSalesOrdersDashboard([FromRoute(Name = "client_id")] int clientId, CancellationToken cancellationToken) =>
        Ok(await dashboards.GetSalesOrdersDashboardAsync(clientId, cancellationToken));

    /// <summary>The ASN and inventory dashboard.</summary>
    /// <param name="clientId">Must be the caller's own client, otherwise 401.</param>
    /// <param name="cancellationToken">Cancelled when the caller disconnects.</param>
    [HttpGet("asn-inventory/{client_id}")]
    [ErrorCode("ASN_INVENTORY_DASHBOARD_GET", Message = ErrorMessage, Details = "An error occurred while retrieving Asn and Inventory Dashboard for Client Id: {client_id}")]
    [ProducesResponseType<AsnInventoryDashboard>(StatusCodes.Status200OK)]
    public async Task<ActionResult<AsnInventoryDashboard>> GetAsnInventoryDashboard([FromRoute(Name = "client_id")] int clientId, CancellationToken cancellationToken) =>
        Ok(await dashboards.GetAsnInventoryDashboardAsync(clientId, cancellationToken));

    /// <summary><b>Returns the ASN and inventory dashboard</b>, not the returns widgets: a v1 bug kept so the contract does not change (see IDashboardService.GetReturnsDashboardAsync).</summary>
    /// <param name="clientId">Must be the caller's own client, otherwise 401.</param>
    /// <param name="cancellationToken">Cancelled when the caller disconnects.</param>
    [HttpGet("returns/{client_id}")]
    [ErrorCode("RETURNS_DASHBOARD_GET", Message = ErrorMessage, Details = "An error occurred while retrieving the Returns Dashboard for Client Id: {client_id}")]
    [ProducesResponseType<AsnInventoryDashboard>(StatusCodes.Status200OK)]
    public async Task<ActionResult<AsnInventoryDashboard>> GetReturnsDashboard([FromRoute(Name = "client_id")] int clientId, CancellationToken cancellationToken) =>
        Ok(await dashboards.GetAsnInventoryDashboardAsync(clientId, cancellationToken));
}
