using ClientPortal.Api.Common;
using ClientPortal.Application.Facilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClientPortal.Api.Controllers;

/// <summary>Warehouse facilities (reference data).</summary>
[ApiController]
[Route("api/v1/facilities")]
[Authorize]
[Produces("application/json")]
public sealed class FacilitiesController(IFacilityService facilities) : ControllerBase
{
    /// <summary>Lists all facilities.</summary>
    [HttpGet]
    [ErrorCode("GET_FACILITIES", Message = "Error getting facilities.", Details = "An error occurred while getting facilities")]
    [ProducesResponseType<IReadOnlyList<FacilityDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<FacilityDto>>> GetFacilities(CancellationToken cancellationToken) =>
        Ok(await facilities.GetFacilitiesAsync(cancellationToken));
}
