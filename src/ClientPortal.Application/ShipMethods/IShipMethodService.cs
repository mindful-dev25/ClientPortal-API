namespace ClientPortal.Application.ShipMethods;

public interface IShipMethodService
{
    /// <summary>All shipping methods, or an empty list.</summary>
    Task<IReadOnlyList<ShipMethodDto>> GetShippingMethodsAsync(CancellationToken cancellationToken);
}
