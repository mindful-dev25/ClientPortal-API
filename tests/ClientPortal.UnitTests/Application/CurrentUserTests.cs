using ClientPortal.Application.Common.Exceptions;
using ClientPortal.Application.Common.Security;
using NSubstitute;

namespace ClientPortal.UnitTests.Application;

public sealed class CurrentUserTests
{
    [Fact]
    public void Own_client_is_allowed()
    {
        var user = Substitute.For<ICurrentUser>();
        user.ClientId.Returns(7);

        user.EnsureCanAccessClient(7);
    }

    [Theory]
    [InlineData(8)]
    [InlineData(0)] // no client_id 0 / admin exception (Phase 1 decision)
    public void Other_clients_are_refused_with_401_as_in_v1(int clientId)
    {
        var user = Substitute.For<ICurrentUser>();
        user.ClientId.Returns(7);
        user.IsAdmin.Returns(true);

        var ex = Assert.Throws<ClientAccessDeniedException>(() => user.EnsureCanAccessClient(clientId));
        Assert.Equal(clientId, ex.ClientId);
    }
}
