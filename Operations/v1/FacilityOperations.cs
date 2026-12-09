using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ClientPortal_API.DTOs.v1.Facility;
using ClientPortal_API.Utility.v1;
using ClientPortal_API.Services.v1.Facility;

namespace ClientPortal_API.Operations.v1
{
    [ApiController]
    [Route("api/v1/facilities")]
    [Authorize]
    public class FacilityOperations : ControllerBase
	{
        private readonly ILogger<FacilityOperations> _log;
        private readonly IFacilityService _facilityService;

        public FacilityOperations(ILogger<FacilityOperations> log, IFacilityService facilityService)
        {
            _log = log;
            _facilityService = facilityService;
        }

        [HttpGet]
		public async Task<ActionResult<List<FacilityDTO.GetFacilities>>> GetFacilities()
		{
            try
            {
                _log.LogInformation("Request received to get facilities");
                return new OkObjectResult(await _facilityService.GetFacilities());
            }
            catch (UnauthorizedAccessException ex)
            {
                return ResponseUtility.CreateErrorResponse(
                    401,
                    ex,
                    "GET_FACILITIES",
                    "An error occurred while getting facilities",
                    "Error getting facilities."
                );
            }
            catch (Exception ex)
            {
                _log.LogError(ex, ex.Message);

                if (ex.Message.Contains("not found") || ex.Message.Contains("does not exist"))
                {
                    return new NotFoundResult();
                }

                return ResponseUtility.CreateErrorResponse(
                    500,
                    ex,
                    "GET_FACILITIES",
                    "An error occurred while getting facilities",
                    "Error getting facilities."
                );
            }
        }
    }
}

