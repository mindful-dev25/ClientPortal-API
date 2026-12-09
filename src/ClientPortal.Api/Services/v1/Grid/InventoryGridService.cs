using System.Data;
using System.Text.Json;

using ClientPortal_API.Data.v1;
using ClientPortal_API.DTOs.v1;
using ClientPortal_API.Utility.v1;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;

namespace ClientPortal_API.Services.v1;

public class InventoryGridService : IGridService<GridResult<GridDTO.GetInventory>, GridDTO.GetInventoryGridSearchParameters>
{
    private readonly DataContext _context;
    private readonly ILogger _log;
    private readonly IConfiguration _config;
    private readonly IMemoryCache _cache;

    // Cache Defaults
    private int _slidingCacheTTL = 60;
    private int _absoluteCacheTTL = 3600;

    public InventoryGridService(DataContext context, ILogger<InventoryGridService> log, IMemoryCache cache, IConfiguration config)
    {
        _context = context;
        _config = config;
        _cache = cache;
        _log = log;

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

    public async Task<GridResult<GridDTO.GetInventory>> GetDataAsync(int clientId, GridDTO.GetInventoryGridSearchParameters searchParameters)
    {
        var serviceCacheKey = $"grid_inventory_{clientId}_page_{searchParameters.PageNumber}_pageSize_{searchParameters.PageSize}_{searchParameters.GetCacheUinqueString()}";

        if (_cache.TryGetValue(serviceCacheKey, out GridResult<GridDTO.GetInventory>? inventory))
        {
            _log.LogInformation($"Getting Inventory Grid from cache for clientId {clientId}");
        }
        else
        {
            List<SqlParameter> parameters = new List<SqlParameter>();
            DbUtility.AddGridParameters(parameters, searchParameters);
            DbUtility.AddIntParameter(parameters, "@clientId", clientId);
            DbUtility.AddStringParameter(parameters, "@sku", searchParameters.Sku);
            DbUtility.AddStringParameter(parameters, "@title", searchParameters.Title);
            DbUtility.AddStringParameter(parameters, "@supplier_name", searchParameters.SupplierName);
            DbUtility.AddIntParameter(parameters, "@inventory_id", searchParameters.InventoryId);
            DbUtility.AddBoolParameter(parameters, "@inactive", searchParameters.Inactive);
            DbUtility.AddBoolParameter(parameters, "@back_ordered", searchParameters.BackOrdered);
            DbUtility.AddBoolParameter(parameters, "@has_case_qty", searchParameters.HasCaseQty);
            DbUtility.AddIntParameter(parameters, "@count", searchParameters.Count);
            DbUtility.AddStringParameter(parameters, "@count_operator", searchParameters.CountOperator);
            DbUtility.AddBoolParameter(parameters, "@low_inventory", searchParameters.LowInventory);
            DbUtility.AddBoolParameter(parameters, "@out_of_stock", searchParameters.OutOfStock);
            DbUtility.AddBoolParameter(parameters, "@damaged", searchParameters.Damaged);

            using (SqlConnection sqlConnection = new SqlConnection(_config["ConnectionStrings:OWDDB"]))
            using (SqlCommand sqlCmdSelect = new SqlCommand("p_portal_grid_inventory_list_json_search", sqlConnection))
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
                        inventory = JsonSerializer.Deserialize<GridResult<GridDTO.GetInventory>>(DbUtility.getStringFromDataTable(dtResult), options) ?? new GridResult<GridDTO.GetInventory>();

                        var cacheEntryOptions = new MemoryCacheEntryOptions()
                            .SetSlidingExpiration(TimeSpan.FromSeconds(_slidingCacheTTL))
                            .SetAbsoluteExpiration(TimeSpan.FromSeconds(_absoluteCacheTTL))
                            .SetPriority(CacheItemPriority.Normal)
                            .SetSize(1024);

                        _cache.Set(serviceCacheKey, inventory, cacheEntryOptions);
                    }
                    else
                    {
                        inventory = new GridResult<GridDTO.GetInventory>() { };
                    }
                }
            }
        }

        return inventory ?? new GridResult<GridDTO.GetInventory>() { };
    }
}