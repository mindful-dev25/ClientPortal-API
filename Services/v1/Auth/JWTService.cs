using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ClientPortal_API.Schemas.v1;
using System.Security.Cryptography;
using ClientPortal_API.Utility.v1.Crypto;

namespace ClientPortal_API.Services.v1
{
    public class JWTService : IJWTService
    {
        private readonly IConfiguration _config;

        public JWTService(IConfiguration config)
        {
            _config = config;
        }

        /// <summary>
        /// Generates an Access Token and a Refresh Token for the given user 
        /// </summary>
        /// <param name="owdUser">User Object</param>
        /// <returns></returns>
        public Auth.Tokens GenerateToken(Auth.OwdUsers owdUser)
        {
            return GenerateJWTTokens(owdUser);
        }

        /// <summary>
        /// Generates a new Access Token and a new Refresh Token for the given user
        /// </summary>
        /// <param name="owdUser">User Object</param>
        /// <returns></returns>
        public Auth.Tokens GenerateRefreshToken(Auth.OwdUsers owdUser)
        {
            return GenerateJWTTokens(owdUser);
        }

        /// <summary>
        /// Generates a new Access Token and a new Refresh Token for the given user
        /// </summary>
        /// <param name="owdUser">User Object</param>
        /// <returns></returns>
	    private Auth.Tokens GenerateJWTTokens(Auth.OwdUsers owdUser)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var tokenKey = Encoding.UTF8.GetBytes(_config["JWT:Key"]);
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new Claim[]
                    {
                        new Claim("username", owdUser.login),
                        new Claim("name", owdUser.name),
                        new Claim("client_id", owdUser.client_fkey.ToString()),
                        new Claim("email", owdUser.email),
                        new Claim("is_admin", owdUser.is_admin.ToString()),
                        new Claim("wms_api_key", Blowfish.EncryptData( owdUser.client_fkey.ToString(), _config["XMLAPI:AuthKey"]))
                    }),
                    Expires = DateTime.Now.AddMinutes(360),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(tokenKey), SecurityAlgorithms.HmacSha256Signature)
                };
                var token = tokenHandler.CreateToken(tokenDescriptor);
                var refreshToken = GenerateRefreshToken();
                return new Auth.Tokens { Token = tokenHandler.WriteToken(token), RefreshToken = refreshToken };
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// Generates a new Refresh Token
        /// </summary>
        /// <returns></returns>
	    private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }

        /// <summary>
        /// Validates the given Access Token
        /// </summary>
        /// <param name="token">Access Token</param>
        /// <returns></returns>
	    public ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
        {
            var Key = Encoding.UTF8.GetBytes(_config["JWT:Key"]);

            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Key),
                ClockSkew = TimeSpan.Zero
            };
            
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);
                JwtSecurityToken jwtSecurityToken = securityToken as JwtSecurityToken;

                if (jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                {
                    throw new SecurityTokenException("Tokens have been compromised");
                }

                return principal;
            }
            catch (Exception ex)
            {
                // A bad or tampered token is an authentication failure (401), not a server error.
                throw new UnauthorizedAccessException("Invalid tokens provided", ex);
            }
        }            
    }
}
