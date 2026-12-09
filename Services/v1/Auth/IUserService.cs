using ClientPortal_API.DTOs.v1;
using ClientPortal_API.Schemas.v1;

namespace ClientPortal_API.Services.v1
{
    public interface IUserService
    {
        Task<Auth.OwdUsers> IsValidUser(AuthDTO.PostLoginCredentials user);
        Task<Auth.OwdUsers> GetUserByUsername(string username);
        Auth.UserRefreshTokens AddUserRefreshTokens(Auth.UserRefreshTokens user);
        Auth.UserRefreshTokens GetSavedRefreshTokens(string username, string refreshtoken);
        void DeleteUserRefreshTokens(string username, string refreshToken);
        int SaveCommit();
    }
}
