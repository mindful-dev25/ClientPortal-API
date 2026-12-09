using System.Text.Json;

using ClientPortal_API.DTOs.v1;
using ClientPortal_API.Schemas.v1;
using ClientPortal_API.Services.v1;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ClientPortal_API.Utility.v1;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;

namespace ClientPortal_API.Operations.v1
{
    [Tags("Grid Operations")]
    [ApiController]
    [Route("api/client-portal/v1/orders")]
    [Authorize]
    public class OrdersGridOperations : ControllerBase
    {
        private readonly IGridService<GridResult<GridDTO.GetOrder>, GridDTO.GetOrderGridSearchParameters> _orderGridService;
        private readonly ILogger<OrdersGridOperations> _log;

        public OrdersGridOperations(ILogger<OrdersGridOperations> log, IGridService<GridResult<GridDTO.GetOrder>, GridDTO.GetOrderGridSearchParameters> orderGridService)
        {
            _log = log;
            _orderGridService = orderGridService;
        }

        [HttpGet("client/{client_id}")]
        public async Task<ActionResult<List<GridDTO.GetOrder>>> GetOrders(int client_id, [FromQuery] GridDTO.GetOrderGridSearchParameters searchParameters)
        {
            _log.LogInformation($"Request received to get the Client Dashboard. Client Id: {client_id}");

            try
            {
                #region Validate Model

                if (!ModelState.IsValid)
                {
                    throw new InvalidOperationException(
                            ValidationExtension.GetFullErrorMessage(ModelState)
                        );
                }

                #endregion

                var clientId = User.Claims.FirstOrDefault(c => c.Type == "client_id")?.Value;

                if (clientId != client_id.ToString() && clientId != "0")
                {
                    // throw new UnauthorizedAccessException($"You are not authorized to view this resource.");
                }

                var validateSearchParameters = searchParameters.Validate(new ValidationContext(searchParameters));

                if (validateSearchParameters.Count() > 0)
                {
                    throw new ArgumentException(
                         $"Invalid input: {string.Join(", ", validateSearchParameters.Select(s => s.ErrorMessage).ToArray())}");
                }

                var data = await _orderGridService.GetDataAsync(client_id, searchParameters);

                var paginationHeader = new
                {
                    data.CurrentPage,
                    data.PageSize,
                    data.TotalRows,
                    data.TotalPages,
                    data.IsLastPage
                };

                Response.Headers.Add("X-Pagination", JsonSerializer.Serialize(paginationHeader));

                if (data.Items.IsNullOrEmpty())
                {
                    return new NoContentResult();
                }

                return new OkObjectResult(data.Items);
            }
            catch (UnauthorizedAccessException ex)
            {
                List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                {
                    new API.ErrorResponse
                    {
                        errorCode = "ORDERS_GET_GRID",
                        errorDetails = $"An error occurred while retrieving Orders for Client Id: {client_id}",
                        errorMessage = "Error retrieving Orders.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "ORDERS_GET_GRID",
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
                        errorCode = "ORDERS_GET_GRID",
                        errorDetails = $"An error occurred while retrieving Orders for Client Id: {client_id}",
                        errorMessage = "Error retrieving Orders.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "ORDERS_GET_GRID",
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
