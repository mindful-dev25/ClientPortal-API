using ClientPortal_API.Schemas.v1;
using ClientPortal_API.Services.v1.Asn;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ClientPortal_API.DTOs.v1.Asn;
using ClientPortal_API.Utility.v1;
using static ClientPortal_API.Schemas.v1.API;
using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Primitives;

namespace ClientPortal_API.Operations.v1
{
    namespace ClientPortal_API.Operations.v1
    {
        [Tags("Asn Operations")]
        [ApiController]
        [Route("api/v1/asn")]
        [Authorize]
        public class AsnOperations : ControllerBase
        {
            private readonly IAsnService _asnService;
            private readonly ILogger<AsnOperations> _log;
            public AsnOperations(IAsnService asnService, ILogger<AsnOperations> log)
            {
                _asnService = asnService;
                _log = log;
            } 
            
            /// <summary>
            /// Create an ASN
            /// </summary>
            /// <param name="updateAsn"></param>
            /// <returns></returns>
            [HttpPost]
            public async Task<ActionResult<AsnDTO.GetAsn>> CreateAsn(AsnDTO.UpdateAsn updateAsn)
            {
                _log.LogInformation($"Request received to create a new ASN");

                #region Payload Validations 

                // Content Type
                if (Request.Headers.TryGetValue("content-type", out StringValues contentType))
                {
                    if (contentType.Equals("application/json").Equals(false))
                    {
                        return new BadRequestResult();
                    }
                }
                else
                {
                    return new BadRequestResult();
                }

                if (Request.ContentLength == 0)
                {
                    return new BadRequestResult();
                }

                #endregion Payload Validations

                try
                {
                    // Get the client id for the user
                    string? clientId = User.Claims.Where(c => c.Type == "client_id").Select(x => x.Value).FirstOrDefault();

                    #region Validate Model

                    if (!ModelState.IsValid)
                    {
                        throw new ArgumentException(
                                ValidationExtension.GetFullErrorMessage(ModelState)
                            );
                    }

                    #endregion

                    // Set username for createdBy field
                    updateAsn.CreatedBy = User.Claims.Where(c => c.Type == "username").Select(x => x.Value).FirstOrDefault();

                    var asn = await _asnService.UpsertAsnAsync(Int32.Parse(clientId), updateAsn);

                    return new OkObjectResult(asn);
                }
                catch (UnauthorizedAccessException ex)
                {
                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "ASN_CREATE",
                            errorDetails = $"An error occurred while creating a new ASN.",
                            errorMessage = "Error creating Asn.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ASN_CREATE",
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
                catch(ArgumentException ex)
                {
                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "ASN_CREATE",
                            errorDetails = $"An error occurred while creating a new ASN.",
                            errorMessage = "Error creating Asn.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ASN_CREATE",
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
                            errorCode = "ASN_CREATE",
                            errorDetails = $"An error occurred while creating a new ASN.",
                            errorMessage = "Error creating Asn.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ASN_CREATE",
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

            /// <summary>
            /// Return an ASN
            /// </summary>
            /// <param name="id"></param>
            /// <returns></returns>
            [HttpGet("{id}")]
            public async Task<ActionResult<AsnDTO.GetAsn>> GetAsn(int id)
            {

                _log.LogInformation($"Request received to get the asn with Id: {id}");

                try
                {
                    // Check if client allowed to see the asn
                    string? clientId = User.Claims.Where(c => c.Type == "client_id").Select(x => x.Value).FirstOrDefault();

                    AsnDTO.GetAsn asn = await _asnService.GetAsnById(id);
                    
                    if (clientId != asn.ClientFKey.ToString())
                    {
                        throw new UnauthorizedAccessException($"You are not authorized to view this resource.");
                    }

                    if (asn.ASNId > 0)
                        return new OkObjectResult(asn);
                    else
                        return new NotFoundResult();
                }
                catch (UnauthorizedAccessException ex)
                {
                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "ASN_GET",
                            errorDetails = $"An error occurred while retrieving Asn with Id: {id}",
                            errorMessage = "Error retrieving Asn.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ASN_GET",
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
                        errorCode = "ASN_GET",
                        errorDetails = $"An error occurred while retrieving Asn with Id: {id}",
                        errorMessage = "Error retrieving Asn.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "ASN_GET",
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

            /// <summary>
            /// Update an ASN
            /// </summary>
            /// <param name="id"></param>
            /// <param name="updateAsn"></param>
            /// <returns></returns>
            [HttpPut("{id}")]
            public async Task<ActionResult<AsnDTO.GetAsn>> UpdateAsn(int id, AsnDTO.UpdateAsn updateAsn)
            {
                _log.LogInformation($"Request received to update ASN: {id}");

                #region Payload Validations 

                // Content Type
                if (Request.Headers.TryGetValue("content-type", out StringValues contentType))
                {
                    if (contentType.Equals("application/json").Equals(false))
                    {
                        return new BadRequestResult();
                    }
                }
                else
                {
                    return new BadRequestResult();
                }

                if (Request.ContentLength == 0)
                {
                    return new BadRequestResult();
                }

                #endregion Payload Validations

                try
                {
                    // Check if client allowed to update the asn
                    string? clientId = User.Claims.Where(c => c.Type == "client_id").Select(x => x.Value).FirstOrDefault();

                    AsnDTO.GetAsn asn = await _asnService.GetAsnById(id);

                    if (clientId != asn.ClientFKey.ToString())
                    {
                        throw new UnauthorizedAccessException($"You are not authorized edit to this resource.");
                    }

                    #region Validate Model

                    if (!ModelState.IsValid)
                    {
                        throw new ArgumentException(
                                ValidationExtension.GetFullErrorMessage(ModelState)
                            );
                    }

                    #endregion

                    // Set username for createdBy field
                    updateAsn.CreatedBy = User.Claims.Where(c => c.Type == "username").Select(x => x.Value).FirstOrDefault();

                    var updatedAsn = await _asnService.UpsertAsnAsync(Int32.Parse(clientId), updateAsn, id);

                    return new OkObjectResult(updatedAsn);
                }
                catch (UnauthorizedAccessException ex)
                {
                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "ASN_UPDATE",
                            errorDetails = $"An error occurred while updating Asn with Id: {id}",
                            errorMessage = "Error updating Asn.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ASN_UPDATE",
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
                        errorCode = "ASN_UPDATE",
                        errorDetails = $"An error occurred while updating Asn with Id: {id}",
                        errorMessage = "Error updating Asn.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "ASN_UPDATE",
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
                            errorCode = "ASN_UPDATE",
                            errorDetails = $"An error occurred while updating Asn with Id: {id}",
                            errorMessage = "Error updating Asn.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ASN_UPDATE",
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

            /// <summary>
            /// Deactivate an ASN
            /// </summary>
            /// <param name="id"></param>
            /// <returns></returns>
            [HttpPatch("{id}/deactivate")]
            public async Task<ActionResult> DeactivateAsn(int id)
            {
                _log.LogInformation($"Request received to deactivate ASN: {id}");

                try
                {
                    // Check if client allowed to see the asn
                    string? clientId = User.Claims.Where(c => c.Type == "client_id").Select(x => x.Value).FirstOrDefault();

                    AsnDTO.GetAsn asn = await _asnService.GetAsnById(id);

                    if (clientId != asn.ClientFKey.ToString())
                    {
                        throw new UnauthorizedAccessException($"You are not authorized to view this resource.");
                    }

                    await _asnService.DeactivateAsnAsync(Int32.Parse(clientId), id);

                    return new AcceptedResult();
                }
                catch (UnauthorizedAccessException ex)
                {
                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "ASN_DEACTIVATE",
                            errorDetails = $"An error occurred while trying to deactivate ASN with Id: {id}",
                            errorMessage = "Error deactivating ASN.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ASN_DEACTIVATE",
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
                            errorCode = "ASN_DEACTIVATE",
                            errorDetails = $"An error occurred while trying to deactivate ASN with Id: {id}",
                            errorMessage = "Error deactivating ASN.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ASN_DEACTIVATE",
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

            /// <summary>
            /// Create an ASN Item
            /// </summary>
            /// <param name="id"></param>
            /// <param name="createAsnItem"></param>
            /// <returns></returns>
            [HttpPost("{id}/item")]
            public async Task<ActionResult<AsnDTO.AsnItem>> CreateAsnItem(int id, AsnDTO.UpdateAsnItem createAsnItem)
            {
                _log.LogInformation($"Request received to add an item on ASN: {id}");

                #region Payload Validations 

                // Content Type
                if (Request.Headers.TryGetValue("content-type", out StringValues contentType))
                {
                    if (contentType.Equals("application/json").Equals(false))
                    {
                        return new BadRequestResult();
                    }
                }
                else
                {
                    return new BadRequestResult();
                }

                if (Request.ContentLength == 0)
                {
                    return new BadRequestResult();
                }

                #endregion Payload Validations

                try
                {
                    // Check if client allowed to update the asn
                    string? clientId = User.Claims.Where(c => c.Type == "client_id").Select(x => x.Value).FirstOrDefault();

                    AsnDTO.GetAsn asn = await _asnService.GetAsnById(id);

                    if (clientId != asn.ClientFKey.ToString())
                    {
                        throw new UnauthorizedAccessException($"You are not authorized edit to this resource.");
                    }
                    
                    #region Validate Model

                    if (!ModelState.IsValid)
                    {
                        throw new ArgumentException(
                                ValidationExtension.GetFullErrorMessage(ModelState)
                            );
                    }

                    #endregion

                    AsnDTO.AsnItem createdItem = await _asnService.UpsertAsnItemAsync(createAsnItem, Int32.Parse(clientId), id);

                    return new OkObjectResult(createdItem);
                }
                catch (UnauthorizedAccessException ex)
                {
                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "ASN_ITEM_CREATE",
                            errorDetails = $"An error occurred while adding Item to ASN Id: {id}",
                            errorMessage = "Error adding Item to ASN.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ASN_ITEM_CREATE",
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
                            errorCode = "ASN_ITEM_CREATE",
                            errorDetails = $"An error occurred while adding Item to ASN Id: {id}",
                            errorMessage = "Error adding Item to ASN.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ASN_ITEM_CREATE",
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

                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "ASN_ITEM_CREATE",
                            errorDetails = $"An error occurred while adding Item to ASN Id: {id}",
                            errorMessage = "Error adding Item to ASN.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ASN_ITEM_CREATE",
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

                    // Throw 409 for duplicate key entry
                    if (ex.Message.Contains("duplicate key"))
                    {
                        error.StatusCode = 409;
                        errors[1].errorMessage = $"It seems the item you are trying to add already exsists on the ASN: {id}";
                    }

                    if (ex.Message.Contains("not found") || ex.Message.Contains("does not exist"))
                    {
                        error.StatusCode = 404;
                    }

                    return error;
                }
            }

            /// <summary>
            /// Update an ASN Item
            /// </summary>
            /// <param name="id"></param>
            /// <param name="itemId"></param>
            /// <param name="updateAsnItem"></param>
            /// <returns></returns>
            [HttpPut("{id}/item/{itemId}")]
            public async Task<ActionResult> UpdateAsnItem(int id, int itemId, AsnDTO.UpdateAsnItem updateAsnItem)
            {
                _log.LogInformation($"Request received to update Item: {itemId} on ASN: {id}");

                #region Payload Validations 

                // Content Type
                if (Request.Headers.TryGetValue("content-type", out StringValues contentType))
                {
                    if (contentType.Equals("application/json").Equals(false))
                    {
                        return new BadRequestResult();
                    }
                }
                else
                {
                    return new BadRequestResult();
                }

                if (Request.ContentLength == 0)
                {
                    return new BadRequestResult();
                }

                #endregion Payload Validations

                try
                {
                    // Check if client allowed to update the asn
                    string? clientId = User.Claims.Where(c => c.Type == "client_id").Select(x => x.Value).FirstOrDefault();

                    AsnDTO.GetAsn asn = await _asnService.GetAsnById(id);

                    if (clientId != asn.ClientFKey.ToString())
                    {
                        throw new UnauthorizedAccessException($"You are not authorized edit to this resource.");
                    }
                    // Check if asn exists

                    #region Validate Model

                    if (!ModelState.IsValid)
                    {
                        throw new ArgumentException(
                                ValidationExtension.GetFullErrorMessage(ModelState)
                            );
                    }

                    #endregion

                    // Set username for createdBy field

                    var updatedItem = await _asnService.UpsertAsnItemAsync(updateAsnItem, Int32.Parse(clientId), id, itemId);

                    return new OkObjectResult(updatedItem);
                }
                catch (UnauthorizedAccessException ex)
                {
                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "ASN_ITEM_UPDATE",
                            errorDetails = $"An error occurred while updating Item Id: {itemId} on ASN Id: {id}",
                            errorMessage = "Error updating Item on an ASN.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ASN_ITEM_UPDATE",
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
                        errorCode = "ASN_ITEM_UPDATE",
                        errorDetails = $"An error occurred while updating Item Id: {itemId} on ASN Id: {id}",
                        errorMessage = "Error updating Item on an ASN.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "ASN_ITEM_UPDATE",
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
                            errorCode = "ASN_ITEM_UPDATE",
                             errorDetails = $"An error occurred while updating Item Id: {itemId} on ASN Id: {id}",
                            errorMessage = "Error updating Item on an ASN.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ASN_ITEM_UPDATE",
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

            /// <summary>
            /// Deletes an Item from an ASN
            /// </summary>
            /// <param name="id"></param>
            /// <param name="itemId"></param>
            /// <returns></returns>
            [HttpDelete("{id}/item/{itemId}")]
            public async Task<ActionResult> DeleteAsnItem(int id, int itemId)
            {
                _log.LogInformation($"Request received to delete Item: {itemId} on ASN: {id}");

                try
                {
                    // Check if client allowed to see the asn
                    string? clientId = User.Claims.Where(c => c.Type == "client_id").Select(x => x.Value).FirstOrDefault();

                    AsnDTO.GetAsn asn = await _asnService.GetAsnById(id);

                    if (clientId != asn.ClientFKey.ToString())
                    {
                        throw new UnauthorizedAccessException($"You are not authorized to edit this resource.");
                    }

                    await _asnService.DeleteAsnItemAsync(itemId);

                    return new AcceptedResult();
                }
                catch (UnauthorizedAccessException ex)
                {
                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "ASN_ITEM_DELETE",
                            errorDetails = $"An error occurred while trying to delete Item with Id: {itemId} on ASN with Id: {id}",
                            errorMessage = "Error deactivating ASN.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ASN_ITEM_DELETE",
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
                            errorCode = "ASN_ITEM_DELETE",
                            errorDetails = $"An error occurred while trying to delete Item with Id: {itemId} on ASN with Id: {id}",
                            errorMessage = "Error deactivating ASN.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ASN_ITEM_DELETE",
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
            
            /// <summary>
            /// Removes all Item from an ASN
            /// </summary>
            /// <param name="id"></param>
            /// <returns></returns>
            [HttpDelete("{id}/delete-items")]
            public async Task<ActionResult> DeleteAsnItems(int id)
            {
                try
                {
                    await _asnService.DeleteAsnItems(id);

                    return NoContent();
                }
                catch (Exception ex)
                {
                    return ResponseUtility.CreateErrorResponse(
                        500,
                        ex,
                        "ASN_ITEMS_DELETE",
                        $"An error occurred while deleting asn items with asnId: {id}",
                        "Error deleting asn items."
                    );
                }
            }

            [HttpPost("{id}/bulk-import-asn-items")]
            public async Task<ActionResult> BulkImportAsnItems(int id, AsnDTO.BulkImportAsnItems payload)
            {
                try
                {
                    await _asnService.BulkImportAsnItems(id, payload);

                    return NoContent();
                }
                catch (Exception ex)
                {
                    return ResponseUtility.CreateErrorResponse(
                        500,
                        ex,
                        "BULK_IMPORT_ASN_ITEMS",
                        "An error occurred while bulk importing asn items",
                        "Error bulk importing asn items."
                    );
                }
            }

            /// <summary>
            /// Clones an ASN Record
            /// </summary>
            /// <param name="id">ASN ID</param>
            /// <param name="isBlind">If true then ASN is cloned with the inventory items</param>
            /// <returns></returns>
            [HttpPost("{id}/clone")]
            public async Task<ActionResult<AsnDTO.GetAsn>> CloneAsn(int id, [FromQuery] bool isBlind = false)
            {
                _log.LogInformation($"Request received to add an item on ASN: {id}");

                try
                {
                    // Check if client allowed to update the asn
                    string? clientId = User.Claims.Where(c => c.Type == "client_id").Select(x => x.Value).FirstOrDefault();

                    AsnDTO.GetAsn asn = await _asnService.GetAsnById(id);

                    if (clientId != asn.ClientFKey.ToString())
                    {
                        throw new UnauthorizedAccessException($"You are not authorized edit to this resource.");
                    }

                    var username = User.Claims.Where(c => c.Type == "username").Select(x => x.Value).FirstOrDefault();

                    AsnDTO.GetAsn createdItem = await _asnService.CloneAsnAsync(Int32.Parse(clientId), username, id, isBlind);

                    return new OkObjectResult(createdItem);
                }
                catch (UnauthorizedAccessException ex)
                {
                    List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                    {
                        new API.ErrorResponse
                        {
                            errorCode = "ASN_CLONE",
                            errorDetails = $"An error occurred while trying to clone ASN Id: {id}",
                            errorMessage = "Error cloning ASN.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ASN_CLONE",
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
                            errorCode = "ASN_CLONE",
                            errorDetails = $"An error occurred while trying to clone ASN Id: {id}",
                            errorMessage = "Error cloning ASN.",
                            errorInfoUrl = null
                        },
                        new API.ErrorResponse
                        {
                            errorCode = "ASN_CLONE",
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