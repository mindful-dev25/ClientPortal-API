using ClientPortal_API.Utility.v1;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

using ClientPortal_API.DTOs.v1;
using ClientPortal_API.Schemas.v1;
using ClientPortal_API.Services.v1;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClientPortal_API.Operations.v1
{
    [Tags("Grid Operations")]
    [ApiController]
    [Route("api/client-portal/v1/asn")]
    [Authorize]
    public class AsnsGridOperations : ControllerBase
    {
        private readonly IGridService<GridResult<GridDTO.GetAsn>, GridDTO.GetAsnGridSearchParameters> _asnGridService;
        private readonly ILogger<AsnsGridOperations> _log;


        public AsnsGridOperations(ILogger<AsnsGridOperations> log, IGridService<GridResult<GridDTO.GetAsn>, GridDTO.GetAsnGridSearchParameters> asnGridService)
        {
            _log = log;
            _asnGridService = asnGridService;
        }

        [HttpGet("client/{clientId:int}")]
        public async Task<ActionResult<GridResult<GridDTO.GetAsn>>> GetAsns(int clientId, [FromQuery] GridDTO.GetAsnGridSearchParameters searchParameters)
        {
            _log.LogInformation($"Request received to get the Asn Grid. Client Id: {clientId}");

            try
            {
                // Callers only see their own client's ASNs; no client_id 0 exception (plan S2).
                User.EnsureBelongsToClient(clientId);

                var validateSearchParameters = searchParameters.Validate(new ValidationContext(searchParameters));

                if (validateSearchParameters.Count() > 0) 
                {
                    throw new ArgumentException(
                         $"Invalid input: {string.Join(", ", validateSearchParameters.Select(s => s.ErrorMessage).ToArray())}");
                }

                var data = await _asnGridService.GetDataAsync(clientId, searchParameters);
                var paginationHeader = new
                {
                    data.CurrentPage,
                    data.PageSize,
                    data.TotalRows,
                    data.TotalPages,
                    data.IsLastPage
                };

                Response.Headers.Add("X-Pagination", JsonSerializer.Serialize(paginationHeader));

                return new OkObjectResult(data.Items);
            }
            catch (UnauthorizedAccessException ex)
            {
                List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                {
                    new API.ErrorResponse
                    {
                        errorCode = "ASN_GRID_GET",
                        errorDetails = $"An error occurred while retrieving ASNs for Client Id: {clientId}",
                        errorMessage = "Error retrieving ASNs.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "ASN_GRID_GET",
                        errorDetails = ex.InnerException?.Message,
                        errorMessage = ex.Message,
                        errorInfoUrl = null
                    }
                };

                var errorResponses = new API.ErrorResponses()
                {
                    errorResponses = errors.ToArray()
                };

                var error = new ObjectResult(errorResponses)
                {
                    StatusCode = 401
                };

                return error;
            }
            catch (Exception ex)
            {
                _log.LogError(ex, ex.Message);

                if (ex is NotFoundException)
                {
                    return new NotFoundResult();
                }

                List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                {
                    new API.ErrorResponse
                    {
                        errorCode = "ASN_GRID_GET",
                        errorDetails = $"An error occurred while retrieving ASNs for Client Id: {clientId}",
                        errorMessage = "Error retrieving ASNs.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "ASN_GRID_GET",
                        errorDetails = ex.InnerException?.Message,
                        errorMessage = ex.Message,
                        errorInfoUrl = null
                    }
                };

                var errorResponses = new API.ErrorResponses()
                {
                    errorResponses = errors.ToArray()
                };

                var error = new ObjectResult(errorResponses)
                {
                    StatusCode = 500
                };

                return error;
            }
        }
    }
}
