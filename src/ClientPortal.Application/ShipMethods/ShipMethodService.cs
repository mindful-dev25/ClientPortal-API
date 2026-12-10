namespace ClientPortal.Application.ShipMethods;

/// <summary>
/// Ship methods use case. Not cached, as in v1. (v1 passed a list name, "Service", that the procedure
/// never used; it is gone.)
/// </summary>
internal sealed class ShipMethodService(IShipMethodRepository shipMethods) : IShipMethodService
{
    public Task<IReadOnlyList<ShipMethodDto>> GetShippingMethodsAsync(CancellationToken cancellationToken) =>
        shipMethods.GetAllAsync(cancellationToken);
}
