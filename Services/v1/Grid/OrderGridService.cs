using System.Data;
using System.Text.Json;
using System.Globalization;

using ClientPortal_API.Data.v1;
using ClientPortal_API.DTOs.v1;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;
using ClientPortal_API.Utility.v1;

namespace ClientPortal_API.Services.v1;

public class OrderGridService : IGridService<GridResult<GridDTO.GetOrder>, GridDTO.GetOrderGridSearchParameters>
{
    private readonly DataContext _context;
    private readonly IConfiguration _config;
    private readonly ILogger _log;
    private readonly IMemoryCache _cache;

    // Cache Defaults
    private int _slidingCacheTTL = 60;
    private int _absoluteCacheTTL = 3600;

    public OrderGridService(DataContext context, ILogger<OrderGridService> log, IMemoryCache cache, IConfiguration config)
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

    /// <summary>
    /// Returns a list of Order Problems for the specified search criteria
    /// </summary>
    /// <param name="clientId">Client Id</param>
    /// <param name="searchParameters">Search Parameters</param>
    /// <returns></returns>
    public async Task<GridResult<GridDTO.GetOrder>> GetDataAsync(int clientId, GridDTO.GetOrderGridSearchParameters searchParameters)
    {
        var serviceCacheKey = $"grid_orders_{clientId}_page_{searchParameters.PageNumber}_pageSize_{searchParameters.PageSize}_{searchParameters.GetCacheUinqueString()}";

        if (_cache.TryGetValue(serviceCacheKey, out GridResult<GridDTO.GetOrder>? orders))
        {
            _log.LogInformation($"Getting Sales Order Grid from cache for clientId {clientId}");
        }
        else
        {
            List<SqlParameter> parameters = new List<SqlParameter>();
            #region Create SQL Parameters
            DbUtility.AddGridParameters(parameters, searchParameters);
            DbUtility.AddIntParameter(parameters, "@clientId", clientId);
            DbUtility.AddStringParameter(parameters, "@order_reference", searchParameters.OrderReference);
            DbUtility.AddBoolParameter(parameters, "@is_held", searchParameters.IsHeld);
            DbUtility.AddBoolParameter(parameters, "@is_shipped", searchParameters.IsShipped);
            DbUtility.AddBoolParameter(parameters, "@is_void", searchParameters.IsVoid);
            DbUtility.AddStringParameter(parameters, "@customer_name", searchParameters.CustomerName);
            DbUtility.AddStringParameter(parameters, "@customer_email", searchParameters.CustomerEmail);
            DbUtility.AddStringParameter(parameters, "@customer_state", searchParameters.CustomerState);
            DbUtility.AddStringParameter(parameters, "@company_name", searchParameters.CompanyName);
            DbUtility.AddStringParameter(parameters, "@sku", searchParameters.Sku);
            DbUtility.AddStringParameter(parameters, "@po_number", searchParameters.PoNumber);
            DbUtility.AddStringParameter(parameters, "@group_name", searchParameters.GroupName);
            DbUtility.AddStringParameter(parameters, "@internal_reference", searchParameters.InternalReference);
            DbUtility.AddStringParameter(parameters, "@tracking_number", searchParameters.TrackingNumber);
            DbUtility.AddDateParameter(parameters, "@created_start_date", searchParameters.CreatedStartDate);
            DbUtility.AddDateParameter(parameters, "@created_end_date", searchParameters.CreatedEndDate);
            DbUtility.AddDateParameter(parameters, "@shipped_start_date", searchParameters.ShippedStartDate);
            DbUtility.AddDateParameter(parameters, "@shipped_end_date", searchParameters.ShippedEndDate);
            DbUtility.AddBoolParameter(parameters, "@is_back_order", searchParameters.BackOrderStatus);
            DbUtility.AddStringParameter(parameters, "@facility", searchParameters.Facility);
            #endregion

            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(_config["ConnectionStrings:OWDDB"]))
                using (SqlCommand sqlCmdSelect = new SqlCommand("p_portal_grid_order_list_json", sqlConnection))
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
                            var resultsString = DbUtility.getStringFromDataTable(dtResult);

                            var options = new JsonSerializerOptions
                            {
                                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                            };
                            orders = JsonSerializer.Deserialize<GridResult<GridDTO.GetOrder>>(resultsString, options) ?? new GridResult<GridDTO.GetOrder>();

                            TextInfo textInfo = new CultureInfo("en-US", false).TextInfo;
                            if (orders.Items != null)
                            {
                                foreach (var order in orders.Items)
                                {
                                    if (order.CustomerName != null)
                                    {
                                        order.CustomerName = textInfo.ToTitleCase(order.CustomerName.ToLower());
                                    }
                                }
                            }

                            var cacheEntryOptions = new MemoryCacheEntryOptions()
                                .SetSlidingExpiration(TimeSpan.FromSeconds(_slidingCacheTTL))
                                .SetAbsoluteExpiration(TimeSpan.FromSeconds(_absoluteCacheTTL))
                                .SetPriority(CacheItemPriority.Normal)
                                .SetSize(1024);

                            _cache.Set(serviceCacheKey, orders, cacheEntryOptions);
                        }
                        else
                        {
                            orders = new GridResult<GridDTO.GetOrder>() { };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        return orders;
    }
}