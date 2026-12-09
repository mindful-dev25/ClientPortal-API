
using ClientPortal_API.Schemas.v1;
using ClientPortal_API.Data.v1;
using Microsoft.AspNetCore.Identity;
using ClientPortal_API.DTOs.v1;
using Microsoft.EntityFrameworkCore;

namespace ClientPortal_API.Services.v1
{
    public class UserService : IUserService
    {
        private readonly DataContext _context;

        public UserService(DataContext context)
        {
            _context = context;
        }
        
        /// <summary>
        /// Adds a new user with their refresh token to the database
        /// </summary>
        /// <param name="user">User Refresh Tokens Object</param>
        /// <returns></returns>
        public Auth.UserRefreshTokens AddUserRefreshTokens(Auth.UserRefreshTokens user)
        {
            _context.userRefreshToken.Add(user);
            return user;
        }

        /// <summary>
        /// Deletes a user's refresh token from the database
        /// </summary>
        /// <param name="username">Username</param>
        /// <param name="refreshToken">Refresh Token</param>
        public void DeleteUserRefreshTokens(string username, string refreshToken)
        {
            var item = _context.userRefreshToken.FirstOrDefault(x => x.UserName == username && x.RefreshToken == refreshToken);
            if (item != null)
            {
                _context.userRefreshToken.Remove(item);
            }
        }
        
        /// <summary>
        /// Gets a user's refresh token from the database
        /// </summary>
        /// <param name="username">Username</param>
        /// <param name="refreshToken">Refresh Token</param>
        /// <returns></returns>
        public Auth.UserRefreshTokens GetSavedRefreshTokens(string username, string refreshToken)
        {
            return _context.userRefreshToken.FirstOrDefault(x => x.UserName == username && x.RefreshToken == refreshToken && x.IsActive == true);
        }

        /// <summary>
        /// Saves changes to the database
        /// </summary>
        /// <returns></returns>
        public int SaveCommit()
        {
            return _context.SaveChanges();
        }

        /// <summary>
        /// Checks if the user is valid
        /// </summary>
        /// <param name="userCreds">User Credentials Object</param>
        /// <returns></returns>
        public async Task<Auth.OwdUsers> IsValidUser(AuthDTO.PostLoginCredentials userCreds)
        {
            Auth.OwdUsers? owdUser = new Auth.OwdUsers();
            // Inactive accounts cannot log in (plan S9).
            owdUser = await _context.owdUsers.Where(x => x.login.Equals(userCreds.Username)).Where(y => y.password.Equals(userCreds.Password)).Where(z => z.is_active).FirstOrDefaultAsync();
            return owdUser;
        }

        /// <summary>
        /// Gets a user by their username
        /// </summary>
        /// <param name="username">Username</param>
        /// <returns></returns>
        public async Task<Auth.OwdUsers> GetUserByUsername(string username)
        {
            Auth.OwdUsers? owdUser = new Auth.OwdUsers();
            owdUser = await _context.owdUsers.Where(x => x.login.Equals(username)).FirstOrDefaultAsync();
            return owdUser;
        }
    }
}