using System.Data;
using System.Text;
using System.Text.Json;

using ClientPortal_API.Data.v1;
using ClientPortal_API.DTOs.v1;
using ClientPortal_API.Utility.v1;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace ClientPortal_API.Services.v1;

public class AsnGridService : IGridService<GridResult<GridDTO.GetAsn>, GridDTO.GetAsnGridSearchParameters>
{
    private readonly DataContext _context;
    private readonly ILogger _log;
    private readonly IConfiguration _config;
    private readonly IMemoryCache _cache;

    // Cache Defaults
    private int _slidingCacheTTL = 60;
    private int _absoluteCacheTTL = 3600;

    private readonly ICacheInvalidator _cacheInvalidator;

    public AsnGridService(DataContext context, ILogger<AsnGridService> log, IMemoryCache cache, IConfiguration config, ICacheInvalidator cacheInvalidator)
    {
        _context = context;
        _config = config;
        _cache = cache;
        _log = log;
        _cacheInvalidator = cacheInvalidator;

        SetCacheTTL();
    }

    private void SetCacheTTL()
    {
        if (_config["MemCache:SlidingTTL"] is not null)
        {
            _slidingCacheTTL = int.Parse(_config["MemCache:SlidingTTL"]);
        }

        if (_config["MemCache:AbsoluteTTL"] is not null)
        {
            _absoluteCacheTTL = int.Parse(_config["MemCache:AbsoluteTTL"]);
        }
    }

    public async Task<GridResult<GridDTO.GetAsn>> GetDataAsync(int clientId, GridDTO.GetAsnGridSearchParameters searchParameters)
    {
        var serviceCacheKey = $"grid_asn_{clientId}_page_{searchParameters.PageNumber}_pageSize_{searchParameters.PageSize}_{searchParameters.GetCacheUinqueString()}";

        if (_cache.TryGetValue(serviceCacheKey, out GridResult<GridDTO.GetAsn>? asns))
        {
            _log.LogInformation($"Getting ASN Grid from cache for clientId {clientId}");
        }
        else
        {
            List<SqlParameter> parameters = new List<SqlParameter>();
            DbUtility.AddGridParameters(parameters, searchParameters);
            DbUtility.AddIntParameter(parameters, "@clientId", clientId);
            DbUtility.AddIntParameter(parameters, "@status", searchParameters.Status);
            DbUtility.AddStringParameter(parameters, "@client_reference", searchParameters.ClientReference);
            DbUtility.AddStringParameter(parameters, "@client_po", searchParameters.ClientPo);
            DbUtility.AddIntParameter(parameters, "@internal_reference", searchParameters.InternalReference);
            DbUtility.AddStringParameter(parameters, "@shipper_name", searchParameters.ShipperName);
            DbUtility.AddDateParameter(parameters, "@expected_date", searchParameters.ExpectedDate);
            DbUtility.AddStringParameter(parameters, "@sku", searchParameters.Sku);
            DbUtility.AddStringParameter(parameters, "@item_title", searchParameters.ItemTitle);
            DbUtility.AddStringParameter(parameters, "@notes", searchParameters.Notes);
            DbUtility.AddStringParameter(parameters, "@facility_code", searchParameters.Facility);

            using (SqlConnection sqlConnection = new SqlConnection(_config["ConnectionStrings:OWDDB"]))
            using (SqlCommand sqlCmdSelect = new SqlCommand("p_portal_grid_asn_list_json_search", sqlConnection))
            {
                sqlCmdSelect.CommandType = CommandType.StoredProcedure;
                sqlCmdSelect.Parameters.AddRange(parameters.ToArray());

                await sqlConnection.OpenAsync();

                using (SqlDataReader reader = await sqlCmdSelect.ExecuteReaderAsync())
                {
                    DataTable dtResult = new DataTable();
                    dtResult.Load(reader);

                    if (dtResult.Rows.Count > 0)
                    {
                        DbUtility.getStringFromDataTable(dtResult);

                        var options = new JsonSerializerOptions
                        {
                            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                        };
                        asns = JsonSerializer.Deserialize<GridResult<GridDTO.GetAsn>>(DbUtility.getStringFromDataTable(dtResult), options) ?? new GridResult<GridDTO.GetAsn>();

                        var cacheEntryOptions = new MemoryCacheEntryOptions()
                            .SetSlidingExpiration(TimeSpan.FromSeconds(_slidingCacheTTL))
                            .SetAbsoluteExpiration(TimeSpan.FromSeconds(_absoluteCacheTTL))
                            .SetPriority(CacheItemPriority.Normal)
                            .SetSize(1024)
                            // Dropped when this client's ASNs change (AsnService -> InvalidateAsnData).
                            .AddExpirationToken(_cacheInvalidator.GetChangeToken(CacheKeys.AsnGridRegion(clientId)));

                        _cache.Set(serviceCacheKey, asns, cacheEntryOptions);
                    }
                    else
                    {
                        asns = new GridResult<GridDTO.GetAsn>() { };
                    }
                }
            }
        }

        return asns ?? new GridResult<GridDTO.GetAsn>();
    }
}