using ClientPortal_API.Utility.v1;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ClientPortal_API.Services.v1;
using ClientPortal_API.DTOs.v1;
using Microsoft.AspNetCore.Authorization;
using ClientPortal_API.Schemas.v1;
using Microsoft.Extensions.Primitives;
using System.Security.Claims;

namespace ClientPortal_API.Operations.v1
{
    [ApiController]
    [Route("api/v1")]
    [Authorize]
    public class AuthOperations : ControllerBase
    {
        private readonly ILogger<AuthOperations> _log;
        private readonly JWTService _jWTService;
        private readonly UserService _userService;

        public AuthOperations(ILogger<AuthOperations> log, JWTService jWTService, UserService userService)
        {
            _log = log;
            _jWTService = jWTService;
            _userService = userService;
        }

        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicies.Auth)]
        [HttpPost]
        [Route("auth")]
        public async Task<ActionResult<AuthDTO.GetJwtToken>> PostAuthorize(AuthDTO.PostLoginCredentials credentials)
        {
            _log.LogInformation("Request recieved to authorize user");

            try
            {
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

                Auth.OwdUsers validUser = await _userService.IsValidUser(credentials);

                if (validUser == null)
                {
                    throw new UnauthorizedAccessException("Incorrect username or password!");
                }

                var token = _jWTService.GenerateToken(validUser);

                if (token == null)
                {
                    throw new UnauthorizedAccessException("No user found with the provided credentials.");
                }

                // saving refresh token to the db
                Auth.UserRefreshTokens obj = new Auth.UserRefreshTokens
                {
                    RefreshToken = token.RefreshToken,
                    UserName = credentials.Username
                };

                _userService.AddUserRefreshTokens(obj);
                _userService.SaveCommit();

                return Ok(token);
            }
            catch (UnauthorizedAccessException ex)
            {
                List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                {
                    new API.ErrorResponse
                    {
                        errorCode = "AUTHORIZE_POST",
                        errorDetails = $"An error occurred while authorizing user",
                        errorMessage = "Error authorizing user",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "AUTHORIZE_POST",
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
                        errorCode = "AUTHORIZE_POST",
                        errorDetails = $"An error occurred while generating a JWT for user",
                        errorMessage = "Error generating JWT for user.",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "AUTHORIZE_POST",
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

        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicies.Auth)]
        [HttpPost]
        [Route("refresh")]
        public async Task<ActionResult<AuthDTO.GetJwtToken>> PostRefresh(AuthDTO.GetJwtToken token)
        {
            _log.LogInformation("Request recieved to refresh a user session");

            try
            {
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

                ClaimsPrincipal principal = _jWTService.GetPrincipalFromExpiredToken(token.Token);

                string? username = principal.Claims.Where(c => c.Type == "username").Select(x => x.Value).FirstOrDefault();

                if (username == null)
                {
                    throw new UnauthorizedAccessException("Username not found.");
                }

                //Retrieve the saved refresh token from database
                Auth.UserRefreshTokens savedRefreshToken = _userService.GetSavedRefreshTokens(username, token.RefreshToken);

                if (savedRefreshToken == null || savedRefreshToken.RefreshToken != token.RefreshToken)
                {
                    throw new UnauthorizedAccessException("Invalid attempt!");
                }

                Auth.OwdUsers owdUser = await _userService.GetUserByUsername(username);

                // The account may have been removed or deactivated since the token was issued (plan S9).
                if (owdUser == null || !owdUser.is_active)
                {
                    throw new UnauthorizedAccessException("Invalid attempt!");
                }

                Auth.Tokens newJwtToken = _jWTService.GenerateRefreshToken(owdUser);

                if (newJwtToken == null)
                {
                    throw new UnauthorizedAccessException("Invalid attempt!");
                }

                // saving refresh token to the db
                Auth.UserRefreshTokens obj = new Auth.UserRefreshTokens
                {
                    RefreshToken = newJwtToken.RefreshToken,
                    UserName = username
                };

                _userService.DeleteUserRefreshTokens(username, token.RefreshToken);
                _userService.AddUserRefreshTokens(obj);
                _userService.SaveCommit();

                return Ok(newJwtToken);

            }
            catch (UnauthorizedAccessException ex)
            {
                List<API.ErrorResponse> errors = new List<API.ErrorResponse>
                {
                    new API.ErrorResponse
                    {
                        errorCode = "REFRESH_POST",
                        errorDetails = $"An error occurred while authorizing user",
                        errorMessage = "Error authorizing user",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "REFRESH_POST",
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
                        errorCode = "REFRESH_POST",
                        errorDetails = $"An error occurred while generating a Refresh Token",
                        errorMessage = "Error generating Refresh Token",
                        errorInfoUrl = null
                    },
                    new API.ErrorResponse
                    {
                        errorCode = "REFRESH_POST",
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
