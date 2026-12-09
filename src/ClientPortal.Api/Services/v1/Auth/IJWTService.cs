using ClientPortal_API.Schemas.v1;
using System.Security.Claims;

namespace ClientPortal_API.Services.v1
{
    public interface IJWTService
    {
        Auth.Tokens GenerateToken(Auth.OwdUsers owdUser);
        Auth.Tokens GenerateRefreshToken(Auth.OwdUsers owdUser);
        ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
    }
}
