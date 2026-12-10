namespace ClientPortal.Application.ShipMethods;

/// <summary>Reads ship methods. Reference data shared by all clients, so no client filter.</summary>
public interface IShipMethodRepository
{
    Task<IReadOnlyList<ShipMethodDto>> GetAllAsync(CancellationToken cancellationToken);
}
