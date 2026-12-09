using ClientPortal_API.DTOs.v1.Inventory;
using ClientPortal_API.Schemas.v1;
using Microsoft.AspNetCore.Mvc;

namespace ClientPortal_API.Utility.v1
{
	public static class ResponseUtility
    {
        public static ObjectResult CreateErrorResponse(int statusCode, Exception ex, string errorCode, string errorDetails, string errorMessage)
        {
            var errors = new List<API.ErrorResponse>
                {
                    new API.ErrorResponse
                    {
                        errorCode = errorCode,
                        errorDetails = errorDetails,
                        errorMessage = errorMessage,
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = errorCode,
                        errorDetails = ex.InnerException?.Message,
                        errorMessage = ex.Message,
                        errorInfoUrl = null
                    }
                };

            var errorResponses = new API.ErrorResponses()
            {
                errorResponses = errors.ToArray()
            };

            return new ObjectResult(errorResponses)
            {
                StatusCode = statusCode
            };
        }
    }
}

