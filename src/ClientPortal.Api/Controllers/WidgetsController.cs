using ClientPortal.Api.Common;
using ClientPortal.Application.Widgets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClientPortal.Api.Controllers;

/// <summary>Dashboard widgets for one client. The client in the route must be the caller's own (401 otherwise).</summary>
[ApiController]
[Route("api/v1/widgets")]
[Authorize]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public sealed class WidgetsController(IWidgetService widgets) : ControllerBase
{
    private const string WidgetErrorCode = "WIDGET_GET";
    private const string ErrorMessage = "Error retrieving Widget.";

    /// <summary>Today's orders per status.</summary>
    /// <param name="clientId">Must be the caller's own client, otherwise 401.</param>
    /// <param name="cancellationToken">Cancelled when the caller disconnects.</param>
    [HttpGet("todays-orders/{client_id}")]
    [ErrorCode(WidgetErrorCode, Message = ErrorMessage, Details = "An error occurred while retrieving Todays Orders Widget for Client Id: {client_id}")]
    [ProducesResponseType<TodaysOrdersWidget>(StatusCodes.Status200OK)]
    public async Task<ActionResult<TodaysOrdersWidget>> GetTodaysOrders([FromRoute(Name = "client_id")] int clientId, CancellationToken cancellationToken) =>
        Ok(await widgets.GetTodaysOrdersAsync(clientId, cancellationToken));

    /// <summary>Shipped orders per day and channel.</summary>
    /// <param name="clientId">Must be the caller's own client, otherwise 401.</param>
    /// <param name="cancellationToken">Cancelled when the caller disconnects.</param>
    [HttpGet("shipped-orders/{client_id}")]
    [ErrorCode(WidgetErrorCode, Message = ErrorMessage, Details = "An error occurred while retrieving Shipped Orders Widget for Client Id: {client_id}")]
    [ProducesResponseType<IReadOnlyList<DailyChannelTotals>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<DailyChannelTotals>>> GetShippedOrders([FromRoute(Name = "client_id")] int clientId, CancellationToken cancellationToken) =>
        Ok(await widgets.GetShippedOrdersAsync(clientId, cancellationToken));

    /// <summary>Orders per channel for today, month, quarter and year to date.</summary>
    /// <param name="clientId">Must be the caller's own client, otherwise 401.</param>
    /// <param name="cancellationToken">Cancelled when the caller disconnects.</param>
    [HttpGet("sales-orders-by-channel/{client_id}")]
    [ErrorCode(WidgetErrorCode, Message = ErrorMessage, Details = "An error occurred while retrieving Sales Orders by Channel Widget for Client Id: {client_id}")]
    [ProducesResponseType<SalesOrdersByChannelWidget>(StatusCodes.Status200OK)]
    public async Task<ActionResult<SalesOrdersByChannelWidget>> GetSalesOrdersByChannel([FromRoute(Name = "client_id")] int clientId, CancellationToken cancellationToken) =>
        Ok(await widgets.GetSalesOrdersByChannelAsync(clientId, cancellationToken));

    /// <summary>The ten best-selling items.</summary>
    /// <param name="clientId">Must be the caller's own client, otherwise 401.</param>
    /// <param name="cancellationToken">Cancelled when the caller disconnects.</param>
    [HttpGet("top-selling-items/{client_id}")]
    [ErrorCode(WidgetErrorCode, Message = ErrorMessage, Details = "An error occurred while retrieving Top Selling Items Widget for Client Id: {client_id}")]
    [ProducesResponseType<IReadOnlyList<TopSellingItem>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TopSellingItem>>> GetTopSellingItems([FromRoute(Name = "client_id")] int clientId, CancellationToken cancellationToken) =>
        Ok(await widgets.GetTopSellingItemsAsync(clientId, cancellationToken));

    /// <summary>Orders per day and ship method.</summary>
    /// <param name="clientId">Must be the caller's own client, otherwise 401.</param>
    /// <param name="cancellationToken">Cancelled when the caller disconnects.</param>
    [HttpGet("sales-orders-by-ship-method/{client_id}")]
    [ErrorCode(WidgetErrorCode, Message = ErrorMessage, Details = "An error occurred while retrieving Sales Orders by Ship Method Widget for Client Id: {client_id}")]
    [ProducesResponseType<IReadOnlyList<DailyShipMethodTotals>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<DailyShipMethodTotals>>> GetSalesOrdersByShipMethod([FromRoute(Name = "client_id")] int clientId, CancellationToken cancellationToken) =>
        Ok(await widgets.GetSalesOrdersByShipMethodAsync(clientId, cancellationToken));

    /// <summary>On-time and accuracy figures.</summary>
    /// <param name="clientId">Must be the caller's own client, otherwise 401.</param>
    /// <param name="cancellationToken">Cancelled when the caller disconnects.</param>
    [HttpGet("promises-met/{client_id}")]
    [ErrorCode(WidgetErrorCode, Message = ErrorMessage, Details = "An error occurred while retrieving Promises Met Widget for Client Id: {client_id}")]
    [ProducesResponseType<PromisesMetWidget>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PromisesMetWidget>> GetPromisesMet([FromRoute(Name = "client_id")] int clientId, CancellationToken cancellationToken) =>
        Ok(await widgets.GetPromisesMetAsync(clientId, cancellationToken));

    /// <summary>ASNs per status.</summary>
    /// <param name="clientId">Must be the caller's own client, otherwise 401.</param>
    /// <param name="cancellationToken">Cancelled when the caller disconnects.</param>
    [HttpGet("asn/{client_id}")]
    [ErrorCode(WidgetErrorCode, Message = ErrorMessage, Details = "An error occurred while retrieving ASN Widget for Client Id: {client_id}")]
    [ProducesResponseType<AsnWidget>(StatusCodes.Status200OK)]
    public async Task<ActionResult<AsnWidget>> GetAsn([FromRoute(Name = "client_id")] int clientId, CancellationToken cancellationToken) =>
        Ok(await widgets.GetAsnAsync(clientId, cancellationToken));

    /// <summary>Receipts and non-conforming receipts.</summary>
    /// <param name="clientId">Must be the caller's own client, otherwise 401.</param>
    /// <param name="cancellationToken">Cancelled when the caller disconnects.</param>
    [HttpGet("receives/{client_id}")]
    [ErrorCode(WidgetErrorCode, Message = ErrorMessage, Details = "An error occurred while retrieving Receives Widget for Client Id: {client_id}")]
    [ProducesResponseType<ReceivesWidget>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ReceivesWidget>> GetReceives([FromRoute(Name = "client_id")] int clientId, CancellationToken cancellationToken) =>
        Ok(await widgets.GetReceivesAsync(clientId, cancellationToken));

    /// <summary>Products per stock problem.</summary>
    /// <param name="clientId">Must be the caller's own client, otherwise 401.</param>
    /// <param name="cancellationToken">Cancelled when the caller disconnects.</param>
    [HttpGet("inventory/{client_id}")]
    [ErrorCode(WidgetErrorCode, Message = ErrorMessage, Details = "An error occurred while retrieving Inventory Widget for Client Id: {client_id}")]
    [ProducesResponseType<InventoryWidget>(StatusCodes.Status200OK)]
    public async Task<ActionResult<InventoryWidget>> GetInventory([FromRoute(Name = "client_id")] int clientId, CancellationToken cancellationToken) =>
        Ok(await widgets.GetInventoryAsync(clientId, cancellationToken));
}
