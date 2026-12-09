using ClientPortal_API.DTOs.v1;
using ClientPortal_API.Schemas.v1;
using ClientPortal_API.Services.v1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClientPortal_API.Operations.v1
{
    [ApiController]
    [Route("api/v1/widgets")]
    [Authorize]
    public class WidgetOperations : ControllerBase
    {
        private readonly IWidgetService _widgetService;
        private readonly ILogger<WidgetOperations> _log;
        public WidgetOperations(IWidgetService widgetService, ILogger<WidgetOperations> log)
        {
            _widgetService = widgetService;
            _log = log;
        }

        [HttpGet("todays-orders/{client_id}")]
        public async Task<ActionResult<WidgetDTO.GetTodaysOrders>> GetTodaysOrdersWidget(int client_id)
        {

            _log.LogInformation($"Request received to get the Todays Orders Widget. Client Id: {client_id}");

            try
            {
                string? clientId = User.Claims.Where(c => c.Type == "client_id").Select(x => x.Value).FirstOrDefault();

                if (clientId != client_id.ToString())
                {
                    throw new UnauthorizedAccessException($"You are not authorized to view this resource. Client Id: {client_id}");
                }

                WidgetDTO.GetTodaysOrders dashboard = await _widgetService.GetTodaysOrdersWidget(client_id);

                return new OkObjectResult(dashboard);
            }
            catch (UnauthorizedAccessException ex)
            {
                List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                {
                    new API.ErrorResponse
                    {
                        errorCode = "WIDGET_GET",
                        errorDetails = $"An error occurred while retrieving Todays Orders Widget for Client Id: {client_id}",
                        errorMessage = "Error retrieving Widget.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "WIDGET_GET",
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
                        errorCode = "WIDGET_GET",
                        errorDetails = $"An error occurred while retrieving Todays Orders Widget for Client Id: {client_id}",
                        errorMessage = "Error retrieving Widget.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "WIDGET_GET",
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

        [HttpGet("shipped-orders/{client_id}")]
        public async Task<ActionResult<List<WidgetDTO.GetShippedOrders>>> GetShippedOrdersWidget(int client_id)
        {

            _log.LogInformation($"Request received to get the Shipped Orders Widget. Client Id: {client_id}");

            try
            {
                string? clientId = User.Claims.Where(c => c.Type == "client_id").Select(x => x.Value).FirstOrDefault();

                if (clientId != client_id.ToString())
                {
                    throw new UnauthorizedAccessException($"You are not authorized to view this resource. Client Id: {client_id}");
                }

                List<WidgetDTO.GetShippedOrders> dashboard = await _widgetService.GetShippedOrdersWidget(client_id);

                return new OkObjectResult(dashboard);
            }
            catch (UnauthorizedAccessException ex)
            {
                List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                {
                    new API.ErrorResponse
                    {
                        errorCode = "WIDGET_GET",
                        errorDetails = $"An error occurred while retrieving Shipped Orders Widget for Client Id: {client_id}",
                        errorMessage = "Error retrieving Widget.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "WIDGET_GET",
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
                        errorCode = "WIDGET_GET",
                        errorDetails = $"An error occurred while retrieving Shipped Orders Widget for Client Id: {client_id}",
                        errorMessage = "Error retrieving Widget.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "WIDGET_GET",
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

        [HttpGet("sales-orders-by-channel/{client_id}")]
        public async Task<ActionResult<WidgetDTO.GetSalesOrdersByChannel>> GetSalesOrdersByChannelWidget(int client_id)
        {

            _log.LogInformation($"Request received to get the Sales Orders by Channel Widget. Client Id: {client_id}");

            try
            {
                string? clientId = User.Claims.Where(c => c.Type == "client_id").Select(x => x.Value).FirstOrDefault();

                if (clientId != client_id.ToString())
                {
                    throw new UnauthorizedAccessException($"You are not authorized to view this resource. Client Id: {client_id}");
                }

                WidgetDTO.GetSalesOrdersByChannel dashboard = await _widgetService.GetSalesOrdersByChannelWidget(client_id);

                return new OkObjectResult(dashboard);
            }
            catch (UnauthorizedAccessException ex)
            {
                List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                {
                    new API.ErrorResponse
                    {
                        errorCode = "WIDGET_GET",
                        errorDetails = $"An error occurred while retrieving Sales Orders by Channel Widget for Client Id: {client_id}",
                        errorMessage = "Error retrieving Widget.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "WIDGET_GET",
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
                        errorCode = "WIDGET_GET",
                        errorDetails = $"An error occurred while retrieving Sales Orders by Channel Widget for Client Id: {client_id}",
                        errorMessage = "Error retrieving Widget.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "WIDGET_GET",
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

        [HttpGet("top-selling-items/{client_id}")]
        public async Task<ActionResult<List<WidgetDTO.GetTopSellingItems>>> GetTopSellingItemsWidget(int client_id)
        {

            _log.LogInformation($"Request received to get the Top Selling Items Widget. Client Id: {client_id}");

            try
            {
                string? clientId = User.Claims.Where(c => c.Type == "client_id").Select(x => x.Value).FirstOrDefault();

                if (clientId != client_id.ToString())
                {
                    throw new UnauthorizedAccessException($"You are not authorized to view this resource. Client Id: {client_id}");
                }

                List<WidgetDTO.GetTopSellingItems> dashboard = await _widgetService.GetTopSellingItemsWidget(client_id);

                return new OkObjectResult(dashboard);
            }
            catch (UnauthorizedAccessException ex)
            {
                List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                {
                    new API.ErrorResponse
                    {
                        errorCode = "WIDGET_GET",
                        errorDetails = $"An error occurred while retrieving Top Selling Items Widget for Client Id: {client_id}",
                        errorMessage = "Error retrieving Widget.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "WIDGET_GET",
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
                        errorCode = "WIDGET_GET",
                        errorDetails = $"An error occurred while retrieving Top Selling Items Widget for Client Id: {client_id}",
                        errorMessage = "Error retrieving Widget.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "WIDGET_GET",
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

        [HttpGet("sales-orders-by-ship-method/{client_id}")]
        public async Task<ActionResult<List<WidgetDTO.GetSalesOrdersByShipMethod>>> GetSalesOrdersByShipMethodWidget(int client_id)
        {

            _log.LogInformation($"Request received to get the Sales Orders by Ship Method Widget. Client Id: {client_id}");

            try
            {
                string? clientId = User.Claims.Where(c => c.Type == "client_id").Select(x => x.Value).FirstOrDefault();

                if (clientId != client_id.ToString())
                {
                    throw new UnauthorizedAccessException($"You are not authorized to view this resource. Client Id: {client_id}");
                }

                List<WidgetDTO.GetSalesOrdersByShipMethod> dashboard = await _widgetService.GetSalesOrdersByShipMethodWidget(client_id);

                return new OkObjectResult(dashboard);
            }
            catch (UnauthorizedAccessException ex)
            {
                List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                {
                    new API.ErrorResponse
                    {
                        errorCode = "WIDGET_GET",
                        errorDetails = $"An error occurred while retrieving Sales Orders by Ship Method Widget for Client Id: {client_id}",
                        errorMessage = "Error retrieving Widget.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "WIDGET_GET",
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
                        errorCode = "WIDGET_GET",
                        errorDetails = $"An error occurred while retrieving Top Sales Orders by Ship Method Widget for Client Id: {client_id}",
                        errorMessage = "Error retrieving Widget.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "WIDGET_GET",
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

        [HttpGet("promises-met/{client_id}")]
        public async Task<ActionResult<WidgetDTO.GetPromisesMet>> GetPromisesMetWidget(int client_id)
        {

            _log.LogInformation($"Request received to get the Promises Met Widget. Client Id: {client_id}");

            try
            {
                string? clientId = User.Claims.Where(c => c.Type == "client_id").Select(x => x.Value).FirstOrDefault();

                if (clientId != client_id.ToString())
                {
                    throw new UnauthorizedAccessException($"You are not authorized to view this resource. Client Id: {client_id}");
                }

                WidgetDTO.GetPromisesMet dashboard = await _widgetService.GetPromisesMetWidget(client_id);

                return new OkObjectResult(dashboard);
            }
            catch (UnauthorizedAccessException ex)
            {
                List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                {
                    new API.ErrorResponse
                    {
                        errorCode = "WIDGET_GET",
                        errorDetails = $"An error occurred while retrieving Promises Met Widget for Client Id: {client_id}",
                        errorMessage = "Error retrieving Widget.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "WIDGET_GET",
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
                        errorCode = "WIDGET_GET",
                        errorDetails = $"An error occurred while retrieving Promises Met Widget for Client Id: {client_id}",
                        errorMessage = "Error retrieving Widget.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "WIDGET_GET",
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

        [HttpGet("asn/{client_id}")]
        public async Task<ActionResult<WidgetDTO.GetAsn>> GetAsnWidget(int client_id)
        {
            _log.LogInformation($"Request received to get the ASN Widget. Client Id: {client_id}");

            try
            {
                string? clientId = User.Claims.Where(c => c.Type == "client_id").Select(x => x.Value).FirstOrDefault();

                if (clientId != client_id.ToString())
                {
                    throw new UnauthorizedAccessException($"You are not authorized to view this resource. Client Id: {client_id}");
                }

                WidgetDTO.GetAsn dashboard = await _widgetService.GetAsnWidget(client_id);

                return new OkObjectResult(dashboard);
            }
            catch (UnauthorizedAccessException ex)
            {
                List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                {
                    new API.ErrorResponse
                    {
                        errorCode = "WIDGET_GET",
                        errorDetails = $"An error occurred while retrieving ASN Widget for Client Id: {client_id}",
                        errorMessage = "Error retrieving Widget.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "WIDGET_GET",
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
                        errorCode = "WIDGET_GET",
                        errorDetails = $"An error occurred while retrieving Promises Met Widget for Client Id: {client_id}",
                        errorMessage = "Error retrieving Widget.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "WIDGET_GET",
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

        [HttpGet("receives/{client_id}")]
        public async Task<ActionResult<WidgetDTO.GetReceives>> GetReceivesWidget(int client_id)
        {

            _log.LogInformation($"Request received to get the Receives Widget. Client Id: {client_id}");

            try
            {
                string? clientId = User.Claims.Where(c => c.Type == "client_id").Select(x => x.Value).FirstOrDefault();

                if (clientId != client_id.ToString())
                {
                    throw new UnauthorizedAccessException($"You are not authorized to view this resource. Client Id: {client_id}");
                }

                WidgetDTO.GetReceives dashboard = await _widgetService.GetReceivesWidget(client_id);

                return new OkObjectResult(dashboard);
            }
            catch (UnauthorizedAccessException ex)
            {
                List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                {
                    new API.ErrorResponse
                    {
                        errorCode = "WIDGET_GET",
                        errorDetails = $"An error occurred while retrieving Receives Widget for Client Id: {client_id}",
                        errorMessage = "Error retrieving Widget.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "WIDGET_GET",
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
                        errorCode = "WIDGET_GET",
                        errorDetails = $"An error occurred while retrieving Receives Widget for Client Id: {client_id}",
                        errorMessage = "Error retrieving Widget.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "WIDGET_GET",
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

        [HttpGet("inventory/{client_id}")]
        public async Task<ActionResult<WidgetDTO.GetInventory>> GetInventoryWidget(int client_id)
        {

            _log.LogInformation($"Request received to get the Inventory Widget. Client Id: {client_id}");

            try
            {
                string? clientId = User.Claims.Where(c => c.Type == "client_id").Select(x => x.Value).FirstOrDefault();

                if (clientId != client_id.ToString())
                {
                    throw new UnauthorizedAccessException($"You are not authorized to view this resource. Client Id: {client_id}");
                }

                WidgetDTO.GetInventory dashboard = await _widgetService.GetInventoryWidget(client_id);

                return new OkObjectResult(dashboard);
            }
            catch (UnauthorizedAccessException ex)
            {
                List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                {
                    new API.ErrorResponse
                    {
                        errorCode = "WIDGET_GET",
                        errorDetails = $"An error occurred while retrieving Inventory Widget for Client Id: {client_id}",
                        errorMessage = "Error retrieving Widget.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "WIDGET_GET",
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
                        errorCode = "WIDGET_GET",
                        errorDetails = $"An error occurred while retrieving the Inventory Widget for Client Id: {client_id}",
                        errorMessage = "Error retrieving Widget.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "WIDGET_GET",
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
