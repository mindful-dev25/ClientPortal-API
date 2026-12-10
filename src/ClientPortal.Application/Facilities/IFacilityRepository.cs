namespace ClientPortal.Application.Facilities;

/// <summary>Reads facilities. Reference data shared by all clients, so no client filter.</summary>
public interface IFacilityRepository
{
    Task<IReadOnlyList<FacilityDto>> GetAllAsync(CancellationToken cancellationToken);
}
