using ClientPortal_API.Schemas.v1;
using ClientPortal_API.Services.v1;
using ClientPortal_API.Services.v1.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ClientPortal_API.DTOs.v1.Order;
using Azure.Core;
using ClientPortal_API.Migrations;
using ClientPortal_API.Services.v1.Orders.XMLService;
using Microsoft.Extensions.Primitives;
using ClientPortal_API.Utility.v1;
using System;
using System.Text.Json;


namespace ClientPortal_API.Operations.v1
{
    namespace ClientPortal_API.Operations.v1
    {
        [ApiController]
        [Route("api/v1/orders")]
        [Authorize]
        public class OrderOperations : ControllerBase
        {
            private readonly IOrderService _orderService;
            private readonly IXmlOrderService _xmlOrderService;
            private readonly ILogger<OrderOperations> _log;
            public OrderOperations(IOrderService orderService, IXmlOrderService xmlOrderService, ILogger<OrderOperations> log)
            {
                _orderService = orderService;
                _xmlOrderService = xmlOrderService;
                _log = log;
            }

            /// <summary>
            /// Loads the order and checks that it belongs to the caller's client (plan S2).
            /// Throws <see cref="NotFoundException"/> (404) or <see cref="UnauthorizedAccessException"/> (401).
            /// </summary>
            private async Task<OrderDTO.GetOrder> GetOwnedOrderAsync(int orderId)
            {
                OrderDTO.GetOrder order = await _orderService.GetOrderById(orderId);

                if (order.OrderId <= 0)
                {
                    throw new NotFoundException($"Order {orderId} does not exist.");
                }

                User.EnsureBelongsToClient(order.ClientId);

                return order;
            }

            [HttpGet("{orderId}")]
            public async Task<ActionResult<OrderDTO.GetOrder>> GetOrderById(int orderId)
            {

                _log.LogInformation($"Request received to get the order with Id: {orderId}");

                try
                {
                    OrderDTO.GetOrder order = await GetOwnedOrderAsync(orderId);
                    return new OkObjectResult(order);
                }
                catch (UnauthorizedAccessException ex)
                {
                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_GET",
                            errorDetails = $"An error occurred while retrieving Order with Id: {orderId}",
                            errorMessage = "Error retrieving Order.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_GET",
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

                    if (ex is NotFoundException)
                    {
                        return new NotFoundResult();
                    }

                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_GET",
                            errorDetails = $"An error occurred while retrieving Order with Id: {orderId}",
                            errorMessage = "Error retrieving Order.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_GET",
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

            [HttpPatch("{orderId}/unpost")]
            public async Task<ActionResult> PatchUnpostOrder(int orderId)
            {

                _log.LogInformation($"Request received to unpost the order with Id: {orderId}");

                try
                {
                    await GetOwnedOrderAsync(orderId);

                    await _orderService.UnpostOrder(orderId);

                    return new OkResult();
                }
                catch (UnauthorizedAccessException ex)
                {
                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_UNPOST",
                            errorDetails = $"An error occurred while unposting order with id: {orderId}",
                            errorMessage = "Error unposting order.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_UNPOST",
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

                    if (ex is NotFoundException)
                    {
                        return new NotFoundResult();
                    }

                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_UNPOST",
                            errorDetails = $"An error occurred while unposting order with id: {orderId}",
                            errorMessage = "Error unposting order.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_UNPOST",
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

            [HttpPatch("{orderId}/{creator}/unhold")]
            public async Task<ActionResult<UpdateOrderDTO.UpdateOrderResponse>> PatchUnholdOrder(int orderId, string creator)
            {
                _log.LogInformation($"Request received to unhold the order with Id: {orderId}");

                try
                {
                    await GetOwnedOrderAsync(orderId);

                    // The audit user comes from the token. The {creator} route segment is kept so existing
                    // callers still match the route, but its value is ignored (plan S7).
                    string username = User.GetUsername() ?? throw new UnauthorizedAccessException("Username not found.");

                    UpdateOrderDTO.UpdateOrderResponse result = await _orderService.UnholdOrder(orderId, username);

                    return new OkObjectResult(result);
                }
                catch (UnauthorizedAccessException ex)
                {
                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_UNHOLD",
                            errorDetails = $"An error occurred while unholding order with id: {orderId}",
                            errorMessage = "Error unholding order.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_UNHOLD",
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

                    if (ex is NotFoundException)
                    {
                        return new NotFoundResult();
                    }

                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_UNHOLD",
                            errorDetails = $"An error occurred while unholding order with id: {orderId}",
                            errorMessage = "Error unholding order.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_UNHOLD",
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

            [HttpPut("{orderId}")]
            public async Task<ActionResult> UpdateOrderById(int orderId, UpdateOrderDTO.UpdateOrder updateOrder)
            {
                _log.LogInformation($"Request received to update order with id: {orderId}");

                #region Validations

                // Content Type
                if (Request.Headers.TryGetValue("content-type", out StringValues contentType))
                {
                    if (!RequestValidation.IsJsonContentType(contentType))
                    {
                        return new BadRequestResult();
                    }
                }
                else
                {
                    return new BadRequestResult();
                }

                #endregion Validations

                try
                {
                    await GetOwnedOrderAsync(orderId);

                    #region Validate Model

                    // Invalid input is a 400 (was thrown as a plain Exception and returned 500).
                    if (!ModelState.IsValid)
                    {
                        throw new ArgumentException(
                            ValidationExtension.GetFullErrorMessage(ModelState)
                        );
                    }

                    #endregion

                    OrderDTO.GetOrder order = await _orderService.UpdateOrder(orderId, updateOrder);

                    return new OkObjectResult(order);
                }
                catch (UnauthorizedAccessException ex)
                {
                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_UPDATE",
                            errorDetails = $"An error occurred while updating the order.",
                            errorMessage = "Error updating order.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_UPDATE",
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
                catch (ArgumentException ex)
                {
                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_UPDATE",
                            errorDetails = $"An error occurred while updating the order.",
                            errorMessage = "Error updating order.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_UPDATE",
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
                        StatusCode = 400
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
                            errorCode = "ORDER_UPDATE",
                            errorDetails = $"An error occurred while updating the order.",
                            errorMessage = "Error updating order.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_UPDATE",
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

            [HttpPost("{orderId}/event")]
            public async Task<ActionResult<OrderDTO.GetOrderEvent>> PostOrderEvent([FromBody] OrderDTO.PostOrderEvent postOrderEvent, int orderId)
            {
                _log.LogInformation($"Request received to create a new order event for order with id: {orderId}");

                #region Validations

                // Content Type
                if (Request.Headers.TryGetValue("content-type", out StringValues contentType))
                {
                    if (!RequestValidation.IsJsonContentType(contentType))
                    {
                        return new BadRequestResult();
                    }
                }
                else
                {
                    return new BadRequestResult();
                }

                #endregion Validations

                try
                {

                    #region Validate Model

                    if (!ModelState.IsValid)
                    {
                        throw new Exception(
                            ValidationExtension.GetFullErrorMessage(ModelState)
                        );
                    }

                    #endregion

                    string? creator = User.Claims.Where(c => c.Type == "username").Select(x => x.Value).FirstOrDefault();

                    if (creator == null)
                    {
                        throw new UnauthorizedAccessException();
                    }

                    // Set the creator
                    postOrderEvent.Creator = creator;

                    // set the order id
                    postOrderEvent.OrderId = orderId;

                    OrderDTO.GetOrderEvent orderEvent = await _orderService.UpsertOrderEvent(postOrderEvent);

                    return new OkObjectResult(orderEvent);
                }
                catch (UnauthorizedAccessException ex)
                {
                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_EVENT_CREATE",
                            errorDetails = $"An error occurred while creating an event for order with id: {orderId}",
                            errorMessage = "Error creating order event.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_EVENT_CREATE",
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

                    if (ex is NotFoundException)
                    {
                        return new NotFoundResult();
                    }

                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_EVENT_CREATE",
                            errorDetails = $"An error occurred while creating an event for order with id: {orderId}",
                            errorMessage = "Error creating order event.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_EVENT_CREATE",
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

            [HttpPatch("{orderId}/hold")]
            public async Task<ActionResult> PatchHoldOrder([FromBody] UpdateOrderDTO.HoldOrder holdOrder, int orderId)
            {

                _log.LogInformation($"Request received to hold the order with Id: {orderId}");

                try
                {
                    // Check if client allowed to see the order
                    string? clientId = User.Claims.Where(c => c.Type == "client_id").Select(x => x.Value).FirstOrDefault();

                    await _xmlOrderService.HoldOrder(clientId, holdOrder.AuthCode, orderId);

                    return new OkResult();
                }
                catch (UnauthorizedAccessException ex)
                {
                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_HOLD",
                            errorDetails = $"An error occurred while trying to put order with id: {orderId} on hold.",
                            errorMessage = "Error hold order.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_HOLD",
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

                    if (ex is NotFoundException)
                    {
                        return new NotFoundResult();
                    }

                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_HOLD",
                            errorDetails = $"An error occurred while trying to put order with id: {orderId} on hold.",
                            errorMessage = "Error hold order.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_HOLD",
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

            [HttpPatch("{orderId}/void")]
            public async Task<ActionResult> PatchVoidOrder([FromBody] UpdateOrderDTO.VoidOrder holdOrder, int orderId)
            {

                _log.LogInformation($"Request received to void the order with Id: {orderId}");

                try
                {
                    // Check if client allowed to see the order
                    string? clientId = User.Claims.Where(c => c.Type == "client_id").Select(x => x.Value).FirstOrDefault();

                    await _xmlOrderService.VoidOrder(clientId, holdOrder.AuthCode, orderId);

                    return new OkResult();
                }
                catch (UnauthorizedAccessException ex)
                {
                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_VOID",
                            errorDetails = $"An error occurred while voiding order with id: {orderId}",
                            errorMessage = "Error voiding order.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_VOID",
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

                    if (ex is NotFoundException)
                    {
                        return new NotFoundResult();
                    }

                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_VOID",
                            errorDetails = $"An error occurred while voiding order with id: {orderId}",
                            errorMessage = "Error voiding order.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ORDER_VOID",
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

            [HttpPut("{orderId}/line-items")]
            public async Task<ActionResult> UpdateLineItems(int orderId, UpdateOrderDTO.UpdateLineItems updateLineItemsReq)
            {
                _log.LogInformation($"Request received to update line items for order with id: {orderId}");
                #region Validations

                // Content Type
                if (Request.Headers.TryGetValue("content-type", out StringValues contentType))
                {
                    if (!RequestValidation.IsJsonContentType(contentType))
                    {
                        return new BadRequestResult();
                    }
                }
                else
                {
                    return new BadRequestResult();
                }

                #endregion Validations

                try
                {
                    string? clientId = User.Claims.Where(c => c.Type == "client_id").Select(x => x.Value).FirstOrDefault();
                    string? authCode = User.Claims.Where(c => c.Type == "wms_api_key").Select(x => x.Value).FirstOrDefault();

                    #region Validate Model

                    if (!ModelState.IsValid)
                    {
                        throw new Exception(
                            ValidationExtension.GetFullErrorMessage(ModelState)
                        );
                    }

                    #endregion
                    

                    // The response returns the order named in the body, so it must belong to the caller (plan S2).
                    OrderDTO.GetOrder checkOrder = await GetOwnedOrderAsync(Int32.Parse(updateLineItemsReq.OrderId));

                    await _xmlOrderService.UpdateLineItems(clientId, authCode, orderId, updateLineItemsReq.LineItems);

                    checkOrder = await _orderService.GetOrderById(checkOrder.OrderId);

                    return new OkObjectResult(checkOrder);
                }
                catch (UnauthorizedAccessException ex)
                {
                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "LINE_ITEMS_UPDATE",
                            errorDetails = $"An error occurred while updating the line items.",
                            errorMessage = "Error updating line items.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "LINE_ITEMS_UPDATE",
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
                catch (ArgumentException ex)
                {
                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "LINE_ITEMS_UPDATE",
                            errorDetails = $"An error occurred while updating the line items.",
                            errorMessage = "Error updating line items.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "LINE_ITEMS_UPDATE",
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
                        StatusCode = 400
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
                            errorCode = "LINE_ITEMS_UPDATE",
                            errorDetails = $"An error occurred while updating the line items.",
                            errorMessage = "Error updating line items.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "LINE_ITEMS_UPDATE",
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
}
