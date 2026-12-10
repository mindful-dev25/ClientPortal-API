using ClientPortal.Application.Facilities;
using ClientPortal.Infrastructure.Sql;

namespace ClientPortal.Infrastructure.Repositories;

internal sealed class FacilityRepository(IStoredProcedureExecutor procedures) : IFacilityRepository
{
    public const string Procedure = "dbo.p_portal_get_facilities_json";

    public async Task<IReadOnlyList<FacilityDto>> GetAllAsync(CancellationToken cancellationToken) =>
        await procedures.QueryJsonAsync<List<FacilityDto>>(new StoredProcedureCall(Procedure), cancellationToken: cancellationToken)
        ?? new List<FacilityDto>();
}
