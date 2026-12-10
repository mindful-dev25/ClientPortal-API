using ClientPortal.Application.ShipMethods;
using ClientPortal.Infrastructure.Sql;

namespace ClientPortal.Infrastructure.Repositories;

internal sealed class ShipMethodRepository(IStoredProcedureExecutor procedures) : IShipMethodRepository
{
    public const string Procedure = "dbo.p_portal_get_ship_methods_json";

    public async Task<IReadOnlyList<ShipMethodDto>> GetAllAsync(CancellationToken cancellationToken) =>
        await procedures.QueryJsonAsync<List<ShipMethodDto>>(new StoredProcedureCall(Procedure), cancellationToken: cancellationToken)
        ?? new List<ShipMethodDto>();
}
