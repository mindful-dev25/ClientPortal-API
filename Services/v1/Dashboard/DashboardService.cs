using ClientPortal_API.Utility.v1;
using AutoMapper;
using ClientPortal_API.Data.v1;
using ClientPortal_API.DTOs.v1;
using ClientPortal_API.Operations.v1;
using ClientPortal_API.Schemas.v1;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ClientPortal_API.Services.v1
{
    public class DashboardService : IDashboardService
    {
        private readonly IMapper _mapper;
        private readonly IWidgetService _widgetService;
        private readonly ILogger<DashboardService> _log;
        private readonly IConfiguration _config;
        private IMemoryCache _cache;

        // Cache Defaults
        private int _slidingCacheTTL = 60;
        private int _absoluteCacheTTL = 3600;


        public DashboardService(IMapper mapper, IWidgetService widgetService, ILogger<DashboardService> log, IConfiguration config, IMemoryCache cache)
        {
            _mapper = mapper;
            _widgetService = widgetService;
            _config = config;
            _cache = cache;
            _log = log;
            _SetCacheTTL();
        }

        private void _SetCacheTTL()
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
        /// Returns the Client Dashboard with widget data for the given Client Id
        /// </summary>
        /// <param name="clientId">Client Id</param>
        /// <returns></returns>
        public async Task<DashboardDTO.GetClient> GetClientDashboard(int clientId)
        {
            try
            {
                string serviceCacheKey = CacheKeys.ClientDashboard(clientId);

                if (_cache.TryGetValue(serviceCacheKey, out DashboardDTO.GetClient clientDashboard))
                {
                    _log.LogInformation($"Getting Client Dashboard from cache for clientId {clientId}");
                }
                else
                {
                    clientDashboard = new DashboardDTO.GetClient();
                    clientDashboard.PromisesMet = await _widgetService.GetPromisesMetWidget(clientId);
                    clientDashboard.TodaysOrders = await _widgetService.GetTodaysOrdersWidget(clientId);
                    clientDashboard.Asn = await _widgetService.GetAsnWidget(clientId);
                    clientDashboard.Receives = await _widgetService.GetReceivesWidget(clientId);
                    clientDashboard.Inventory = await _widgetService.GetInventoryWidget(clientId);

                    var cacheEntryOptions = new MemoryCacheEntryOptions()
                        .SetSlidingExpiration(TimeSpan.FromSeconds(_slidingCacheTTL))
                        .SetAbsoluteExpiration(TimeSpan.FromSeconds(_absoluteCacheTTL))
                        .SetPriority(CacheItemPriority.Normal)
                        .SetSize(1024);

                    _cache.Set(serviceCacheKey, clientDashboard, cacheEntryOptions);
                }

                return clientDashboard;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Returns the Sales Orders Dashboard with data for the given Client Id
        /// </summary>
        /// <param name="clientId">Client Id</param>
        /// <returns></returns>
        public async Task<DashboardDTO.GetSalesOrders> GetSalesOrdersDashboard(int clientId)
        {
            try
            {
                string serviceCacheKey = $"sales_orders_dashboard_{clientId}";

                if (_cache.TryGetValue(serviceCacheKey, out DashboardDTO.GetSalesOrders salesOrderDashboard))
                {
                    _log.LogInformation($"Getting Sales Orders Dashboard from cache for clientId {clientId}");
                }
                else
                {
                    salesOrderDashboard = new DashboardDTO.GetSalesOrders();
                    salesOrderDashboard.TodaysOrders = await _widgetService.GetTodaysOrdersWidget(clientId);
                    salesOrderDashboard.ShippedOrders = await _widgetService.GetShippedOrdersWidget(clientId);
                    salesOrderDashboard.SalesOrdersByChannel = await _widgetService.GetSalesOrdersByChannelWidget(clientId);
                    salesOrderDashboard.TopSellingItems = await _widgetService.GetTopSellingItemsWidget(clientId);
                    salesOrderDashboard.SalesOrdersByShipMethod = await _widgetService.GetSalesOrdersByShipMethodWidget(clientId);

                    var cacheEntryOptions = new MemoryCacheEntryOptions()
                       .SetSlidingExpiration(TimeSpan.FromSeconds(_slidingCacheTTL))
                       .SetAbsoluteExpiration(TimeSpan.FromSeconds(_absoluteCacheTTL))
                       .SetPriority(CacheItemPriority.Normal)
                       .SetSize(1024);

                    _cache.Set(serviceCacheKey, salesOrderDashboard, cacheEntryOptions);

                }
                return salesOrderDashboard;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Returns the Asn & Inventory Dashboard with data for the given Client Id
        /// </summary>
        /// <param name="clientId">Client Id</param>
        /// <returns></returns>
        public async Task<DashboardDTO.GetAsnInventory> GetAsnInventoryDashboard(int clientId)
        {
            try
            {
                string serviceCacheKey = CacheKeys.AsnInventoryDashboard(clientId);

                if (_cache.TryGetValue(serviceCacheKey, out DashboardDTO.GetAsnInventory asnInventoryDashboard))
                {
                    _log.LogInformation($"Getting ASN & Inventory Dashboard from cache for clientId {clientId}");
                }
                else
                {
                    asnInventoryDashboard = new DashboardDTO.GetAsnInventory();

                    asnInventoryDashboard.Inventory = await _widgetService.GetInventoryWidget(clientId);
                    asnInventoryDashboard.Asn = await _widgetService.GetAsnWidget(clientId);

                    var cacheEntryOptions = new MemoryCacheEntryOptions()
                      .SetSlidingExpiration(TimeSpan.FromSeconds(_slidingCacheTTL))
                      .SetAbsoluteExpiration(TimeSpan.FromSeconds(_absoluteCacheTTL))
                      .SetPriority(CacheItemPriority.Normal)
                      .SetSize(1024);

                    _cache.Set(serviceCacheKey, asnInventoryDashboard, cacheEntryOptions);
                }

                return asnInventoryDashboard;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Returns the Returns Dashboard with data for the given Client Id
        /// </summary>
        /// <param name="clientId">Client Id</param>
        /// <returns></returns>
        public async Task<DashboardDTO.GetReturns> GetReturnsDashboard(int clientId)
        {
            try
            {
                string serviceCacheKey = $"returns_dashboard_{clientId}";

                if (_cache.TryGetValue(serviceCacheKey, out DashboardDTO.GetReturns returnsDashboard))
                {
                    _log.LogInformation($"Getting Returns Dashboard from cache for clientId {clientId}");
                }
                else
                {
                    returnsDashboard = new DashboardDTO.GetReturns();

                    returnsDashboard.ReturnedOrders = await _widgetService.GetReturnedOrdersWidget(clientId);
                    returnsDashboard.AverageReturns = await _widgetService.GetAverageReturnsWidget(clientId);
                    returnsDashboard.AverageUnitsReturned = await _widgetService.GetAverageUnitsReturnedWidget(clientId);
                    returnsDashboard.ReturnedUnits = await _widgetService.GetReturnedUnitsWidget(clientId);
                    returnsDashboard.TopReturnedItems = await _widgetService.GetTopReturnedItemsWidget(clientId);

                    var cacheEntryOptions = new MemoryCacheEntryOptions()
                      .SetSlidingExpiration(TimeSpan.FromSeconds(_slidingCacheTTL))
                      .SetAbsoluteExpiration(TimeSpan.FromSeconds(_absoluteCacheTTL))
                      .SetPriority(CacheItemPriority.Normal)
                      .SetSize(1024);

                    _cache.Set(serviceCacheKey, returnsDashboard, cacheEntryOptions);
                }

                return returnsDashboard;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
