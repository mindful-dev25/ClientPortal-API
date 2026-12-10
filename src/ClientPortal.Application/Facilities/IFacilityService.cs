namespace ClientPortal.Application.Facilities;

public interface IFacilityService
{
    /// <summary>All facilities, or an empty list.</summary>
    Task<IReadOnlyList<FacilityDto>> GetFacilitiesAsync(CancellationToken cancellationToken);
}
