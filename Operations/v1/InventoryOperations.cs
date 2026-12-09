using ClientPortal_API.Schemas.v1;
using ClientPortal_API.Services.v1.Inventory;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ClientPortal_API.DTOs.v1.Inventory;
using ClientPortal_API.Services.v1.Inventory.XMLService;
using ClientPortal_API.Utility.v1;

namespace ClientPortal_API.Operations.v1
{
    namespace ClientPortal_API.Operations.v1
    {
        [ApiController]
        [Route("api/v1/inventory")]
        [Authorize]
        public class InventoryOperations : ControllerBase
        {
            private readonly IInventoryService _inventoryService;
            private readonly IXmlInventoryService _xmlInventoryService;
            private readonly ILogger<InventoryOperations> _log;
            public InventoryOperations(IInventoryService inventoryService,IXmlInventoryService xmlInventoryService, ILogger<InventoryOperations> log)
            {
                _xmlInventoryService = xmlInventoryService;
                _inventoryService = inventoryService;
                _log = log;
            }

            [HttpGet("{inventoryId}")]
            public async Task<ActionResult<InventoryDTO.GetInventory>> GetInventoryById(int inventoryId)
            {

                _log.LogInformation($"Request received to get the inventory with Id: {inventoryId}");

                try
                {
                    // Check if client allowed to see the inventory
                    string? clientId = User.Claims.Where(c => c.Type == "client_id").Select(x => x.Value).FirstOrDefault();

                    InventoryDTO.GetInventory inventory = await _inventoryService.GetInventoryById(inventoryId);
                    
                    if (clientId != inventory.ClientID.ToString())
                    {
                        throw new UnauthorizedAccessException($"You are not authorized to view this resource.");
                    }

                    if (inventory.InventoryID > 0)
                        return new OkObjectResult(inventory);
                    else
                        return new NotFoundResult();
                }
                catch (UnauthorizedAccessException ex)
                {
                    return ResponseUtility.CreateErrorResponse(
                        401,
                        ex,
                        "INVENTORY_GET",
                        $"An error occurred while retrieving Inventory with Id: {inventoryId}",
                        "Error retrieving Inventory."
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
                        "INVENTORY_GET",
                        $"An error occurred while retrieving Inventory with Id: {inventoryId}",
                        "Error retrieving Inventory."
                    );
                }
            }

            [HttpPut("{inventoryId}/deactivate")]
            public async Task<ActionResult> DeactivateInventoryById(int inventoryId)
            {

                _log.LogInformation($"Request received to deactivate the inventory with Id: {inventoryId}");

                try
                {
                    await _inventoryService.DeactivateInventoryById(inventoryId);

                    return NoContent();
                }
                catch (UnauthorizedAccessException ex)
                {
                    return ResponseUtility.CreateErrorResponse(
                        401,
                        ex,
                        "INVENTORY_DEACTIVATE",
                        $"An error occurred while deactivating Inventory with Id: {inventoryId}",
                        "Error deactivating Inventory."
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
                        "INVENTORY_DEACTIVATE",
                        $"An error occurred while deactivating Inventory with Id: {inventoryId}",
                        "Error deactivating Inventory."
                    );
                }
            }
            
            [HttpPut("{inventorySku}/sku-update")]
            public async Task<ActionResult<InventoryDTO.GetInventory>> UpdateInventorySku([FromBody] UpdateInventoryDTO.UpdateInventorySku inventorySkuUpdateReq, string inventorySku)
            {

                _log.LogInformation($"Request received to update inventory sku: {inventorySku}");

                try
                {
                    // Check if client allowed to see the inventory
                    string? authCode = User.Claims.Where(c => c.Type == "wms_api_key").Select(x => x.Value).FirstOrDefault();
                    string? clientId = User.Claims.Where(c => c.Type == "client_id").Select(x => x.Value).FirstOrDefault();

                    await _xmlInventoryService.UpdateInventorySKU(inventorySku, inventorySkuUpdateReq, inventorySkuUpdateReq.FieldsToUpdate, clientId, authCode);
                    
                    return new OkResult();
                }catch (UnauthorizedAccessException ex)
                {
                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "INVENTORY_PUT",
                            errorDetails = $"An error occurred while updating the Inventory SKU.",
                            errorMessage = "Error updating Inventory SKU Item.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "INVENTORY_PUT",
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
                            errorCode = "INVENTORY_PUT",
                            errorDetails = $"An error occurred while updating the Inventory SKU.",
                            errorMessage = "Error updating Inventory SKU Item.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "INVENTORY_PUT",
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

                    if (ex.Message.Contains("not found") || ex.Message.Contains("does not exist"))
                    {
                        return new NotFoundResult();
                    }

                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "INVENTORY_PUT",
                            errorDetails = $"An error occurred while updating the Inventory SKU.",
                            errorMessage = "Error updating Inventory SKU Item.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "INVENTORY_PUT",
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
