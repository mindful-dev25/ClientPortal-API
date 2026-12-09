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
    [Route("api/client-portal/v1/inventory")]
    [Authorize]
    public class InventoryGridOperations : ControllerBase
    {
        private readonly IGridService<GridResult<GridDTO.GetInventory>, GridDTO.GetInventoryGridSearchParameters> _inventoryGridService;
        private readonly ILogger<InventoryGridOperations> _log;

        public InventoryGridOperations(ILogger<InventoryGridOperations> log, IGridService<GridResult<GridDTO.GetInventory>, GridDTO.GetInventoryGridSearchParameters> inventoryGridService)
        {
            _log = log;
            _inventoryGridService = inventoryGridService;
        }

        [HttpGet("client/{client_id}")]
        public async Task<ActionResult<List<GridDTO.GetInventory>>> GetInventory(int client_id, [FromQuery] GridDTO.GetInventoryGridSearchParameters searchParameters)
        {
            _log.LogInformation($"Request received to get the Client Dashboard. Client Id: {client_id}");

            try
            {
                // Check if client allowed to see the inventory
                var clientId = User.Claims.FirstOrDefault(c => c.Type == "client_id")?.Value;

                if (clientId != client_id.ToString())
                {
                    throw new UnauthorizedAccessException($"You are not authorized to view this resource.");
                }

                var validateSearchParameters = searchParameters.Validate(new ValidationContext(searchParameters));

                if (validateSearchParameters.Count() > 0)
                {
                    throw new ArgumentException(
                         $"Invalid input: {string.Join(", ", validateSearchParameters.Select(s => s.ErrorMessage).ToArray())}");
                }

                var data = await _inventoryGridService.GetDataAsync(client_id, searchParameters);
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
                        errorCode = "INVENTORY_GRID_GET",
                        errorDetails = $"An error occurred while retrieving Inventory for Client Id: {client_id}",
                        errorMessage = "Error retrieving Inventory.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "INVENTORY_GRID_GET",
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

                if (ex.Message.Contains("not found") || ex.Message.Contains("does not exist"))
                {
                    return new NotFoundResult();
                }

                List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                {
                    new API.ErrorResponse
                    {
                        errorCode = "INVENTORY_GRID_GET",
                        errorDetails = $"An error occurred while retrieving Inventory for Client Id: {client_id}",
                        errorMessage = "Error retrieving Inventory.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "INVENTORY_GRID_GET",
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
