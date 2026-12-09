namespace ClientPortal_API.Schemas.v1
{
    public partial class Auth
    {
        public class Tokens
        {
            public string Token { get; set; }
            public string RefreshToken { get; set; }
        }
    }
}
