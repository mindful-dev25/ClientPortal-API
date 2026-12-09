using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClientPortal_API.Schemas.v1
{
    public partial class Auth
    {
        [Table("portal_user_refresh_tokens")]
        public class UserRefreshTokens
        {
            [Key]
            public int Id { get; set; }
            [Required]
            public string UserName { get; set; }
            [Required]
            public string RefreshToken { get; set; }
            public bool IsActive { get; set; } = true;
        } 
    }
}
