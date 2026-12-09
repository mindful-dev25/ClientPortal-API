using System.Security.Claims;
using ClientPortal.Api.Common;
using ClientPortal.Application.Common.Security;
using Microsoft.AspNetCore.Http;

namespace ClientPortal.UnitTests.Api;

public sealed class HttpContextCurrentUserTests
{
    [Fact]
    public void Claims_are_read_from_the_token()
    {
        var user = For(new Claim(ClaimNames.ClientId, "7"), new Claim(ClaimNames.Username, "jdoe"), new Claim(ClaimNames.IsAdmin, "True"));

        Assert.True(user.IsAuthenticated);
        Assert.Equal(7, user.ClientId);
        Assert.Equal("jdoe", user.Username);
        Assert.True(user.IsAdmin); // JWTService writes bool.ToString(): "True" / "False"
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("7.5")]
    public void Missing_or_invalid_client_id_is_unauthorized(string? clientId)
    {
        var user = clientId is null ? For() : For(new Claim(ClaimNames.ClientId, clientId));

        Assert.Throws<UnauthorizedAccessException>(() => user.ClientId);
    }

    [Fact]
    public void Missing_username_is_unauthorized_and_missing_admin_flag_is_false()
    {
        var user = For(new Claim(ClaimNames.ClientId, "7"));

        Assert.Throws<UnauthorizedAccessException>(() => user.Username);
        Assert.False(user.IsAdmin);
    }

    [Fact]
    public void No_request_means_not_authenticated()
    {
        var user = new HttpContextCurrentUser(new HttpContextAccessor());

        Assert.False(user.IsAuthenticated);
        Assert.Throws<UnauthorizedAccessException>(() => user.ClientId);
    }

    private static HttpContextCurrentUser For(params Claim[] claims)
    {
        var context = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "Bearer")) };
        return new HttpContextCurrentUser(new HttpContextAccessor { HttpContext = context });
    }
}
