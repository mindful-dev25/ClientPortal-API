using ClientPortal_API.DTOs.v1;
using ClientPortal_API.Schemas.v1;
using ClientPortal_API.Services.v1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ClientPortal_API.DTOs.v1.ShipMethodList;
using ClientPortal_API.Services.v1.ShipMethodList;

namespace ClientPortal_API.Operations.v1
{
    [ApiController]
    [Route("api/v1/shipmethodlists")]
    [Authorize]
    public class ShipMethodListOperations : ControllerBase
    {
        private readonly IShipMethodListService _ShipMethodListService;
        private readonly ILogger<ShipMethodListOperations> _log;
        public ShipMethodListOperations(IShipMethodListService ShipMethodListService, ILogger<ShipMethodListOperations> log)
        {
            _ShipMethodListService = ShipMethodListService;
            _log = log;
        }

        [HttpGet("getshippingmethods")]
        public async Task<ActionResult<ShipMethodListDTO.GetShipMethodList>> GetShippingMethods()
        {
            _log.LogInformation($"Request received to get the Shipping Methods.");

            try
            {
                string? clientId = User.Claims.Where(c => c.Type == "client_id").Select(x => x.Value).FirstOrDefault();

                List<ShipMethodListDTO.GetShipMethodList> shippingMethods = await _ShipMethodListService.GetShipMethodListByListName("Service");

                return new OkObjectResult(shippingMethods);
            }
            catch (UnauthorizedAccessException ex)
            {
                List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                {
                    new API.ErrorResponse
                    {
                        errorCode = "SHIP_METHODS_GET",
                        errorDetails = $"An error occurred while retrieving the Shipping Methods",
                        errorMessage = "Error retrieving Widget.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "SHIP_METHODS_GET",
                        errorDetails = ex.InnerException?.Message,
                        errorMessage = ex.Message,
                        errorInfoUrl = null
                    }
                };

                API.ErrorResponses errorResponses = new API.ErrorResponses()
                {
                    errorResponses = errors.ToArray()
                };

                ObjectResult error = new ObjectResult(errorResponses)
                {
                    StatusCode = 401
                };

                return error;
            }
            catch (Exception ex)
            {
                _log.LogError(ex, ex.Message);

                if (ex.Message.Contains("not found") || ex.Message.Contains("does not exist"))
                {
                    return new NotFoundResult();
                }

                List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                {
                    new API.ErrorResponse
                    {
                        errorCode = "SHIP_METHODS_GET",
                        errorDetails = $"An error occurred while retrieving the Shipping Methods",
                        errorMessage = "Error retrieving Widget.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "SHIP_METHODS_GET",
                        errorDetails = ex.InnerException?.Message,
                        errorMessage = ex.Message,
                        errorInfoUrl = null
                    }
                };

                API.ErrorResponses errorResponses = new API.ErrorResponses()
                {
                    errorResponses = errors.ToArray()
                };

                ObjectResult error = new ObjectResult(errorResponses)
                {
                    StatusCode = 500
                };

                return error;
            }
        }
    }
}
