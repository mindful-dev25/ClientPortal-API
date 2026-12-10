namespace ClientPortal.Application.Facilities;

/// <summary>
/// Facilities use case. Not cached, as in v1: a new facility shows up at once.
/// </summary>
internal sealed class FacilityService(IFacilityRepository facilities) : IFacilityService
{
    public Task<IReadOnlyList<FacilityDto>> GetFacilitiesAsync(CancellationToken cancellationToken) =>
        facilities.GetAllAsync(cancellationToken);
}
