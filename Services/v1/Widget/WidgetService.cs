using ClientPortal_API.Utility.v1;
using AutoMapper;
using ClientPortal_API.Data.v1;
using ClientPortal_API.Schemas.v1;
using ClientPortal_API.DTOs.v1;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;


namespace ClientPortal_API.Services.v1
{
    public class WidgetService : IWidgetService
    {
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly ILogger<WidgetService> _log;
        private IMemoryCache _cache;

        // Cache Defaults
        private int _slidingCacheTTL = 60;
        private int _absoluteCacheTTL = 3600;
        private MemoryCacheEntryOptions _cacheEntryOptions;

        private readonly DataContext _context;
        public WidgetService(IMapper mapper, DataContext context, IConfiguration config, IMemoryCache cache, ILogger<WidgetService> log)
        {
            _mapper = mapper;
            _context = context;
            _cache = cache;
            _config = config;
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

            // Set _cacheOptions with config values if available
            _cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromSeconds(_slidingCacheTTL))
                .SetAbsoluteExpiration(TimeSpan.FromSeconds(_absoluteCacheTTL))
                .SetPriority(CacheItemPriority.Normal)
                .SetSize(1024);
        }

        /// <summary>
        /// Todays Orders Widget for given Client Id
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public async Task<WidgetDTO.GetTodaysOrders> GetTodaysOrdersWidget(int clientId)
        {

            List<Widget.TodaysOrders> todaysOrdersWidgetData = new List<Widget.TodaysOrders>();
            var today = DateTime.Today.ToString("MM/dd/yyyy");
            string serviceCacheKey = $"todays_orders_widget_{clientId}";

            try
            {
                if (_cache.TryGetValue(serviceCacheKey, out WidgetDTO.GetTodaysOrders todaysOrdersWidgetDTO))
                {
                    _log.LogInformation($"Getting Todays Orders Widget from cache for clientId {clientId}");
                }
                else
                {
                    todaysOrdersWidgetDTO = new WidgetDTO.GetTodaysOrders();
                    todaysOrdersWidgetData = await _context.todaysOrdersWidget.Where(x => x.ClientId.Equals(clientId) && x.OrderDate == today).OrderByDescending(item => item.OrderCount).ToListAsync();

                    if (todaysOrdersWidgetData != null)
                    {
                        int totalOrders = 0;

                        var todaysOrdersWidgetDataGrouped = todaysOrdersWidgetData
                            .GroupBy(w => w.OrderStatus)
                            .Select(g => new
                            {
                                OrderStatus = g.Key,
                                OrderCount = g.Sum(w => w.OrderCount)
                            })
                            .ToList();

                        foreach (var item in todaysOrdersWidgetDataGrouped)
                        {
                            switch (item.OrderStatus)
                            {
                                case "At Warehouse":
                                    todaysOrdersWidgetDTO.AtWarehouseCount = item.OrderCount;
                                    break;
                                case "Backorder (Active)":
                                    todaysOrdersWidgetDTO.BackorderActiveCount = item.OrderCount;
                                    break;
                                case "Backorder (On Hold)":
                                    todaysOrdersWidgetDTO.BackorderOnHoldCount = item.OrderCount;
                                    break;
                                case "Shipped":
                                    todaysOrdersWidgetDTO.ShippedCount = item.OrderCount;
                                    break;
                                case "On Hold":
                                    todaysOrdersWidgetDTO.OnHoldCount = item.OrderCount;
                                    break;
                                case "UNKNOWN":
                                    todaysOrdersWidgetDTO.UnknownCount = item.OrderCount;
                                    break;
                                default:
                                    break;
                            }

                            totalOrders += item.OrderCount;
                        }

                        if (totalOrders != 0)
                        {
                            todaysOrdersWidgetDTO.FulfilmentStatusPercent = (int)Math.Round((double)(100 * todaysOrdersWidgetDTO.ShippedCount) / totalOrders);
                        }
                    }

                    _cache.Set(serviceCacheKey, todaysOrdersWidgetDTO, _cacheEntryOptions);
                }

                return todaysOrdersWidgetDTO;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Shipped Orders Widget for given Client Id
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public async Task<List<WidgetDTO.GetShippedOrders>> GetShippedOrdersWidget(int clientId)
        {
            List<Widget.ShippedOrders> shippedOrdersWidgetData = new List<Widget.ShippedOrders>();
            string serviceCacheKey = $"shipped_orders_widget_{clientId}";

            try
            {
                if (_cache.TryGetValue(serviceCacheKey, out List<WidgetDTO.GetShippedOrders> shippedOrdersDTO))
                {
                    _log.LogInformation($"Getting Shipped Orders Widget from cache for clientId {clientId}");
                }
                else
                {
                    shippedOrdersDTO = new List<WidgetDTO.GetShippedOrders>();
                    shippedOrdersWidgetData = await _context.shippedOrdersWidget.Where(x => x.ClientId.Equals(clientId)).OrderByDescending(item => item.ShipDate).ToListAsync();

                    if (shippedOrdersWidgetData != null)
                    {
                        var groups = shippedOrdersWidgetData.GroupBy(d => new { d.ShipDate });

                        foreach (var group in groups)
                        {
                            var shipDate = DateTime.ParseExact(group.Key.ShipDate, "MM/dd/yyyy", null);

                            var shippedOrders = new WidgetDTO.GetShippedOrders
                            {
                                Date = shipDate.ToString("yyyy-MM-dd"),
                                Channels = group.GroupBy(b => new { b.Channel }).Select(d => new WidgetDTO.Channel
                                {
                                    Name = d.Key.Channel,
                                    Total = d.Sum(s => s.Total)
                                }).ToList()
                            };

                            shippedOrdersDTO.Add(shippedOrders);
                        }

                        _cache.Set(serviceCacheKey, shippedOrdersDTO, _cacheEntryOptions);
                    }
                }

                return shippedOrdersDTO;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Sales Orders by Channel for given Client Id
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public async Task<WidgetDTO.GetSalesOrdersByChannel> GetSalesOrdersByChannelWidget(int clientId)
        {
            List<Widget.SalesOrdersByChannel> salesOrdersByChanneWidgetData = new List<Widget.SalesOrdersByChannel>();
            string serviceCacheKey = $"sales_orders_by_channel_widget_{clientId}";

            try
            {
                if (_cache.TryGetValue(serviceCacheKey, out WidgetDTO.GetSalesOrdersByChannel salesOrdersByChannelDTO))
                {
                    _log.LogInformation($"Getting Sales Orders by Channel Widget from cache for clientId {clientId}");
                }
                else
                {
                    salesOrdersByChannelDTO = new WidgetDTO.GetSalesOrdersByChannel();
                    salesOrdersByChanneWidgetData = await _context.salesOrdersByChannelWidget.Where(x => x.ClientId.Equals(clientId)).OrderByDescending(item => item.OrderCount).ToListAsync();

                    if (salesOrdersByChanneWidgetData != null)
                    {
                        DateTime today = DateTime.Today;
                        DateTime monthStart = new DateTime(today.Year, today.Month, 1);
                        DateTime quarterStart = new DateTime(today.Year, ((today.Month - 1) / 3) * 3 + 1, 1);
                        DateTime yearStart = new DateTime(today.Year, 1, 1);

                        List<WidgetDTO.Channel> daySalesOrders = salesOrdersByChanneWidgetData
                            .Where(s => DateTime.ParseExact(s.OrderDate, "MM/dd/yyyy", null) == today)
                            .GroupBy(s => s.OrderChanel)
                            .Select(g => new WidgetDTO.Channel { Name = g.Key, Total = g.Sum(s => s.OrderCount) })
                            .ToList();

                        List<WidgetDTO.Channel> monthSalesOrders = salesOrdersByChanneWidgetData
                            .Where(s => DateTime.ParseExact(s.OrderDate, "MM/dd/yyyy", null) >= monthStart && DateTime.ParseExact(s.OrderDate, "MM/dd/yyyy", null) <= today)
                            .GroupBy(s => s.OrderChanel)
                            .Select(g => new WidgetDTO.Channel { Name = g.Key, Total = g.Sum(s => s.OrderCount) })
                            .ToList();

                        List<WidgetDTO.Channel> quarterSalesOrders = salesOrdersByChanneWidgetData
                            .Where(s => DateTime.ParseExact(s.OrderDate, "MM/dd/yyyy", null) >= quarterStart && DateTime.ParseExact(s.OrderDate, "MM/dd/yyyy", null) <= today)
                            .GroupBy(s => s.OrderChanel)
                            .Select(g => new WidgetDTO.Channel { Name = g.Key, Total = g.Sum(s => s.OrderCount) })
                            .ToList();

                        List<WidgetDTO.Channel> yearSalesOrders = salesOrdersByChanneWidgetData
                            .Where(s => DateTime.ParseExact(s.OrderDate, "MM/dd/yyyy", null) >= yearStart && DateTime.ParseExact(s.OrderDate, "MM/dd/yyyy", null) <= today)
                            .GroupBy(s => s.OrderChanel)
                            .Select(g => new WidgetDTO.Channel { Name = g.Key, Total = g.Sum(s => s.OrderCount) })
                            .ToList();

                        salesOrdersByChannelDTO = new WidgetDTO.GetSalesOrdersByChannel()
                        {
                            Day = daySalesOrders,
                            Month = monthSalesOrders,
                            Quarter = quarterSalesOrders,
                            Year = yearSalesOrders
                        };

                        _cache.Set(serviceCacheKey, salesOrdersByChannelDTO, _cacheEntryOptions);
                    }
                }

                return salesOrdersByChannelDTO;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Top Selling Items Widget for given Client Id
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public async Task<List<WidgetDTO.GetTopSellingItems>> GetTopSellingItemsWidget(int clientId)
        {
            var topSellingItemsWidgetData = new List<Widget.TopSellingItems>();
            string serviceCacheKey = $"top_selling_items_widget_{clientId}";

            try
            {
                if (_cache.TryGetValue(serviceCacheKey, out List<WidgetDTO.GetTopSellingItems> topSellingItemsWidgetDTO))
                {
                    _log.LogInformation($"Getting Top Selling Items Widget from cache for clientId {clientId}");
                }
                else
                {
                    topSellingItemsWidgetDTO = new List<WidgetDTO.GetTopSellingItems>();
                    topSellingItemsWidgetData = await _context.topSellingItemsWidget.Where(x => x.ClientId.Equals(clientId)).OrderByDescending(item => item.InventoryCount)
                    .ToListAsync();

                    if (topSellingItemsWidgetData != null)
                    {
                        topSellingItemsWidgetDTO = topSellingItemsWidgetData
                         .Select((item, index) => new WidgetDTO.GetTopSellingItems
                         {
                             ProductId = item.InventoryNum,
                             SoldQuantity = item.InventoryCount,
                             SoldRank = index + 1,
                             Sku = item.InventoryNum,
                             Name = item.InventoryNum
                         })
                         .Take(10)
                         .ToList();

                        _cache.Set(serviceCacheKey, topSellingItemsWidgetDTO, _cacheEntryOptions);
                    }
                }

                return topSellingItemsWidgetDTO;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Sales Orders by Channel for given Client Id
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public async Task<List<WidgetDTO.GetSalesOrdersByShipMethod>> GetSalesOrdersByShipMethodWidget(int clientId)
        {
            List<Widget.SalesOrdersByShipMethod> salesOrdersByShipMethodData = new List<Widget.SalesOrdersByShipMethod>();
            string serviceCacheKey = $"sales_orders_by_ship_method_widget_{clientId}";

            try
            {
                if (_cache.TryGetValue(serviceCacheKey, out List<WidgetDTO.GetSalesOrdersByShipMethod> salesOrdersByShipMethodDTO))
                {
                    _log.LogInformation($"Getting Sales Orders by Ship Method Widget from cache for clientId {clientId}");
                }
                else
                {
                    salesOrdersByShipMethodDTO = new List<WidgetDTO.GetSalesOrdersByShipMethod>();
                    salesOrdersByShipMethodData = await _context.salesOrdersByShipMethodWidget.Where(x => x.ClientId.Equals(clientId)).OrderByDescending(item => item.Total).ToListAsync();

                    var groups = salesOrdersByShipMethodData.GroupBy(d => new { d.Date });

                    foreach (var group in groups)
                    {
                        var shippedOrders = new WidgetDTO.GetSalesOrdersByShipMethod
                        {
                            Date = group.Key.Date.ToString("yyyy-MM-dd"),
                            Methods = group.GroupBy(b => new { b.Method }).Select(d => new WidgetDTO.ShipMethod
                            {
                                Name = d.Key.Method,
                                Total = d.Sum(s => s.Total)
                            }).ToList()
                        };

                        salesOrdersByShipMethodDTO.Add(shippedOrders);
                    }

                    _cache.Set(serviceCacheKey, salesOrdersByShipMethodDTO, _cacheEntryOptions);
                }
                return salesOrdersByShipMethodDTO;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Promises Mwt Widget for given Client Id
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public async Task<WidgetDTO.GetPromisesMet> GetPromisesMetWidget(int clientId)
        {
            var promisesMetWidgetData = new Widget.PromisesMet();
            string serviceCacheKey = $"promises_met_widget_{clientId}";

            try
            {
                if (_cache.TryGetValue(serviceCacheKey, out WidgetDTO.GetPromisesMet promisesMetDTO))
                {
                    _log.LogInformation($"Getting Promises Met Widget from cache for clientId {clientId}");
                }
                else
                {
                    promisesMetDTO = new WidgetDTO.GetPromisesMet();
                    promisesMetWidgetData = await _context.promisesMetWidget.Where(x => x.ClientId.Equals(clientId))
                        .FirstOrDefaultAsync();

                    if (promisesMetWidgetData != null)
                    {
                        promisesMetDTO = _mapper.Map<WidgetDTO.GetPromisesMet>(promisesMetWidgetData);
                        _cache.Set(serviceCacheKey, promisesMetDTO, _cacheEntryOptions);
                    }
                }

                return promisesMetDTO;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// ASNs Widget for given Client Id
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public async Task<WidgetDTO.GetAsn> GetAsnWidget(int clientId)
        {
            var asnWidgetData = new List<Widget.Asn>();
            string serviceCacheKey = CacheKeys.AsnWidget(clientId);

            try
            {
                if (_cache.TryGetValue(serviceCacheKey, out WidgetDTO.GetAsn asnWidgetDTO))
                {
                    _log.LogInformation($"Getting Promises Met Widget from cache for clientId {clientId}");
                }
                else
                {
                    asnWidgetDTO = new WidgetDTO.GetAsn();
                    asnWidgetData = await _context.asnWidget.Where(x => x.ClientId.Equals(clientId))
                        .ToListAsync();

                    if (asnWidgetData != null)
                    {
                        asnWidgetDTO = new WidgetDTO.GetAsn
                        {
                            PendingCount = asnWidgetData.FirstOrDefault(asn => asn.AsnStatus == "Pending")?.AsnCount ?? 0,
                            ReceivedCount = asnWidgetData.FirstOrDefault(asn => asn.AsnStatus == "Received")?.AsnCount ?? 0,
                            PartialReceiptCount = asnWidgetData.FirstOrDefault(asn => asn.AsnStatus == "Partial Receipt")?.AsnCount ?? 0,
                            CancelledCount = asnWidgetData.FirstOrDefault(asn => asn.AsnStatus == "Cancelled")?.AsnCount ?? 0,
                        };

                        _cache.Set(serviceCacheKey, asnWidgetDTO, _cacheEntryOptions);
                    }
                }

                return asnWidgetDTO;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Receives Widget for given Client Id
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public async Task<WidgetDTO.GetReceives> GetReceivesWidget(int clientId)
        {
            var receivesWidgetData = new Widget.Receives();
            string serviceCacheKey = $"receives_widget_{clientId}";

            try
            {
                if (_cache.TryGetValue(serviceCacheKey, out WidgetDTO.GetReceives receivesWidgetDTO))
                {
                    _log.LogInformation($"Getting Receives Widget from cache for clientId {clientId}");
                }
                else
                {
                    receivesWidgetDTO = new WidgetDTO.GetReceives();
                    receivesWidgetData = await _context.receivesWidget.Where(x => x.ClientId.Equals(clientId))
                        .FirstOrDefaultAsync();

                    if (receivesWidgetData != null)
                    {
                        receivesWidgetDTO = _mapper.Map<WidgetDTO.GetReceives>(receivesWidgetData);
                        _cache.Set(serviceCacheKey, receivesWidgetDTO, _cacheEntryOptions);
                    }
                }
                return receivesWidgetDTO;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Inventory for given Client Id
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public async Task<WidgetDTO.GetInventory> GetInventoryWidget(int clientId)
        {
            var inventoryWidgetData = new List<Widget.Inventory>();
            string serviceCacheKey = $"inventory_widget_{clientId}";

            try
            {
                if (_cache.TryGetValue(serviceCacheKey, out WidgetDTO.GetInventory inventoryWidgetDTO))
                {
                    _log.LogInformation($"Getting Inventory Widget from cache for clientId {clientId}");
                }
                else
                {
                    inventoryWidgetDTO = new WidgetDTO.GetInventory();
                    inventoryWidgetData = await _context.inventoryWidget.Where(x => x.ClientId.Equals(clientId))
                        .ToListAsync();

                    if (inventoryWidgetData != null)
                    {
                        inventoryWidgetDTO = new WidgetDTO.GetInventory
                        {
                            LowStockProductCount = inventoryWidgetData.FirstOrDefault(inv => inv.InventoryStatus == "Low Inventory")?.InventoryCount ?? 0,
                            OutOfStockProductCount = inventoryWidgetData.FirstOrDefault(inv => inv.InventoryStatus == "Out of Stock")?.InventoryCount ?? 0,
                            DamagedProductCount = inventoryWidgetData.FirstOrDefault(inv => inv.InventoryStatus == "Damaged")?.InventoryCount ?? 0,
                        };

                        _cache.Set(serviceCacheKey, inventoryWidgetDTO, _cacheEntryOptions);
                    }
                }
                return inventoryWidgetDTO;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Returned Orders Widget for given Client Id
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public async Task<List<WidgetDTO.GetReturnedOrders>> GetReturnedOrdersWidget(int clientId)
        {
            var returnedOrdersWidgetData = new List<Widget.ReturnedOrders>();
            var returnedOrdersDTO = new List<WidgetDTO.GetReturnedOrders>();
            try
            {
                returnedOrdersWidgetData = await _context.returnedOrdersWidget.Where(x => x.ClientId.Equals(clientId))
                    .ToListAsync();

                if (returnedOrdersWidgetData != null)
                {
                    var groups = returnedOrdersWidgetData.GroupBy(d => new { d.Date });

                    foreach (var group in groups)
                    {
                        var shippedOrders = new WidgetDTO.GetReturnedOrders
                        {
                            Date = group.Key.Date.ToString("yyyy-MM-dd"),
                            Channels = group.GroupBy(b => new { b.Channel }).Select(d => new WidgetDTO.Channel
                            {
                                Name = d.Key.Channel,
                                Total = d.Sum(s => s.Total)
                            }).ToList()
                        };

                        returnedOrdersDTO.Add(shippedOrders);
                    }
                }

                return returnedOrdersDTO;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Average Returns Widget for given Client Id
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public async Task<WidgetDTO.GetAverageReturns> GetAverageReturnsWidget(int clientId)
        {
            var averageReturnsWidgetData = new Widget.AverageReturns();
            var averageReturnsDTO = new WidgetDTO.GetAverageReturns();
            try
            {
                averageReturnsWidgetData = await _context.averageReturnsWidget.Where(x => x.ClientId.Equals(clientId))
                    .FirstOrDefaultAsync();

                if (averageReturnsWidgetData != null)
                {
                    averageReturnsDTO = _mapper.Map<WidgetDTO.GetAverageReturns>(averageReturnsWidgetData);
                }

                return averageReturnsDTO;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Average Units Returned Widget for given Client Id
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public async Task<WidgetDTO.GetAverageUnitsReturned> GetAverageUnitsReturnedWidget(int clientId)
        {
            var averageUnitsReturnedWidgetData = new Widget.AverageUnitsReturned();
            var averageUnitsReturnedDTO = new WidgetDTO.GetAverageUnitsReturned();
            try
            {
                averageUnitsReturnedWidgetData = await _context.averageUnitsReturnedWidget.Where(x => x.ClientId.Equals(clientId))
                    .FirstOrDefaultAsync();

                if (averageUnitsReturnedWidgetData != null)
                {
                    averageUnitsReturnedDTO = _mapper.Map<WidgetDTO.GetAverageUnitsReturned>(averageUnitsReturnedWidgetData);
                }

                return averageUnitsReturnedDTO;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Returned Units Widget for given Client Id
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public async Task<List<WidgetDTO.GetReturnedUnits>> GetReturnedUnitsWidget(int clientId)
        {
            var returnedUnitsWidgetData = new List<Widget.ReturnedUnits>();
            var returnedUnitsDTO = new List<WidgetDTO.GetReturnedUnits>();
            try
            {
                returnedUnitsWidgetData = await _context.returnedUnitsWidget.Where(x => x.ClientId.Equals(clientId))
                    .ToListAsync();

                if (returnedUnitsWidgetData != null)
                {
                    var groups = returnedUnitsWidgetData.GroupBy(d => new { d.Date });

                    foreach (var group in groups)
                    {
                        var shippedOrders = new WidgetDTO.GetReturnedUnits
                        {
                            Date = group.Key.Date.ToString("yyyy-MM-dd"),
                            Channels = group.GroupBy(b => new { b.Channel }).Select(d => new WidgetDTO.Channel
                            {
                                Name = d.Key.Channel,
                                Total = d.Sum(s => s.Total)
                            }).ToList()
                        };

                        returnedUnitsDTO.Add(shippedOrders);
                    }
                }

                return returnedUnitsDTO;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Top Returned Items Widget for given Client Id
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public async Task<List<WidgetDTO.GetTopReturnedItems>> GetTopReturnedItemsWidget(int clientId)
        {
            var topReturnedItemsWidgetData = new List<Widget.TopReturnedItems>();
            var topReturnedItemsDTO = new List<WidgetDTO.GetTopReturnedItems>();
            try
            {
                topReturnedItemsWidgetData = await _context.topReturnedItemsWidget.Where(x => x.ClientId.Equals(clientId))
                    .ToListAsync();

                if (topReturnedItemsWidgetData != null)
                {
                    topReturnedItemsDTO = _mapper.Map<List<WidgetDTO.GetTopReturnedItems>>(topReturnedItemsWidgetData);
                }

                return topReturnedItemsDTO;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
