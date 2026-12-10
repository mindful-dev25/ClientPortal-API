using ClientPortal.Api.Common;
using ClientPortal.Application.ShipMethods;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClientPortal.Api.Controllers;

/// <summary>Shipping methods (reference data).</summary>
[ApiController]
[Route("api/v1/shipmethodlists")]
[Authorize]
[Produces("application/json")]
public sealed class ShipMethodsController(IShipMethodService shipMethods) : ControllerBase
{
    /// <summary>Lists all shipping methods.</summary>
    [HttpGet("getshippingmethods")]
    [ErrorCode("SHIP_METHODS_GET", Message = "Error retrieving the Shipping Methods.", Details = "An error occurred while retrieving the Shipping Methods")]
    [ProducesResponseType<IReadOnlyList<ShipMethodDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<ShipMethodDto>>> GetShippingMethods(CancellationToken cancellationToken) =>
        Ok(await shipMethods.GetShippingMethodsAsync(cancellationToken));
}
