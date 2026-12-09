using AutoMapper;
using ClientPortal_API.Data.v1;
using ClientPortal_API.DTOs.v1.Order;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;
using System.Data;
using System.Text.Json;
using System.Text;
using ClientPortal_API.Schemas.v1;
using ClientPortal_API.Utility.v1.Crypto;
using static ClientPortal_API.Schemas.v1.Auth;
using System.Text.Encodings.Web;
using ClientPortal_API.Utility.v1;
using static ClientPortal_API.Schemas.v1.Dashboard;
using ClientPortal_API.DTOs.v1.Asn;
using System;

namespace ClientPortal_API.Services.v1.Orders
{
    public class OrderService : IOrderService
    {
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly ILogger<IOrderService> _log;

        private readonly DataContext _context;
        public OrderService(IMapper mapper, DataContext context, IConfiguration config, ILogger<IOrderService> log)
        {
            _mapper = mapper;
            _context = context;
            _config = config;
            _log = log;
        }

        /// <summary>
        /// Retrieve the Order for a given Order Id
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public async Task<OrderDTO.GetOrder> GetOrderById(int orderId)
        {
            DataTable dtResult = new DataTable();
            int resultRows = 0;

            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(_config["ConnectionStrings:OWDDB"]))
                {
                    SqlDataAdapter sqlData = new SqlDataAdapter();
                    SqlCommand cmdSql = new SqlCommand();
                    cmdSql.CommandType = CommandType.StoredProcedure;
                    cmdSql.CommandText = "dbo.p_portal_get_order_by_id_json";

                    cmdSql.Parameters.Add(new SqlParameter()
                    {
                        ParameterName = "@orderId",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.Input,
                        IsNullable = false,
                        Value = orderId
                    });

                    sqlConnection.Open();
                    cmdSql.Connection = sqlConnection;

                    sqlData.SelectCommand = cmdSql;
                    resultRows = sqlData.Fill(dtResult);

                    sqlConnection.Close();
                }

                if (resultRows > 0)
                {
                    StringBuilder sbResult = new StringBuilder();

                    foreach (DataRow row in dtResult.Rows)
                    {
                        sbResult.Append(row[0].ToString());
                    }

                    var orderSchema = JsonSerializer.Deserialize<OrderSchema.Order>(sbResult.ToString());
                    var orderDTO = _mapper.Map<OrderDTO.GetOrder>(orderSchema);
                    
                    orderDTO.AuthCode = Blowfish.EncryptData(orderDTO.OrderId + "/" + orderDTO.ClientId + "/" + orderDTO.OrderId, _config["XMLAPI:AuthKey"]);
                    orderDTO.AuthCodeExcelFile = Blowfish.EncryptData("" + orderDTO.OrderId + "/" + orderDTO.ClientId + "/" + orderDTO.OwdReference, _config["XMLAPI:AuthKey"]);
                    
                    if(orderDTO.OrderPackSlip != null) {
                        orderDTO.AuthCodePackSlip = Blowfish.EncryptData("" + orderDTO.OrderId + "/" + orderDTO.OrderPackSlip + "/" + orderDTO.ClientId, _config["XMLAPI:AuthKey"]);
                    }
                
                    return orderDTO;
                }
                else
                {
                    return new OrderDTO.GetOrder { };
                }

            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<string> UnpostOrder(int orderId)
        {
            List<SqlParameter> parameters = new List<SqlParameter>();

            DataTable dtResult = new DataTable();

            try
            {
                #region Input Parameters

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@orderid",
                    SqlDbType = SqlDbType.Int,
                    Direction = ParameterDirection.Input,
                    IsNullable = false,
                    Value = orderId
                });

                #endregion

                #region Output Parameters

                #endregion

                using (SqlConnection sqlConnection = new SqlConnection(_config["ConnectionStrings:OWDDB"]))
                {
                    SqlDataAdapter sqlData = new SqlDataAdapter();
                    SqlCommand cmdSql = new SqlCommand();
                    cmdSql.CommandType = CommandType.StoredProcedure;
                    cmdSql.CommandText = "dbo.p_portal_unpost_order";

                    cmdSql.Parameters.AddRange(parameters.ToArray());

                    sqlConnection.Open();
                    cmdSql.Connection = sqlConnection;

                    sqlData.SelectCommand = cmdSql;
                    sqlData.Fill(dtResult);

                    sqlConnection.Close();
                }

                StringBuilder sbResult = new StringBuilder();

                foreach (DataRow row in dtResult.Rows)
                {
                    sbResult.Append(row[0].ToString());
                }

                return sbResult.ToString();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<UpdateOrderDTO.UpdateOrderResponse> UnholdOrder(int orderId, string creator)
        {
            List<SqlParameter> parameters = new List<SqlParameter>();

            DataTable dtResult = new DataTable();

            try
            {
                #region Input Parameters

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@orderid",
                    SqlDbType = SqlDbType.Int,
                    Direction = ParameterDirection.Input,
                    IsNullable = false,
                    Value = orderId
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@creator",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    IsNullable = false,
                    Value = creator
                });

                #endregion

                #region Output Parameters

                #endregion

                using (SqlConnection sqlConnection = new SqlConnection(_config["ConnectionStrings:OWDDB"]))
                {
                    SqlDataAdapter sqlData = new SqlDataAdapter();
                    SqlCommand cmdSql = new SqlCommand();
                    cmdSql.CommandType = CommandType.StoredProcedure;
                    cmdSql.CommandText = "dbo.p_portal_unhold_order";

                    cmdSql.Parameters.AddRange(parameters.ToArray());

                    sqlConnection.Open();
                    cmdSql.Connection = sqlConnection;

                    sqlData.SelectCommand = cmdSql;
                    sqlData.Fill(dtResult);

                    sqlConnection.Close();
                }

                StringBuilder sbResult = new StringBuilder();

                foreach (DataRow row in dtResult.Rows)
                {
                    sbResult.Append(row[0].ToString());
                }

                var updateOrderSchema = JsonSerializer.Deserialize<UpdateOrderSchema.UpdateOrder>(sbResult.ToString());
                var updateOrderDTO = _mapper.Map<UpdateOrderDTO.UpdateOrderResponse>(updateOrderSchema);

                return updateOrderDTO;
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        /// <summary>
        /// Creates a new order event. At the moment only insert is supported.
        /// </summary>
        /// <param name="orderEvent"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public async Task<OrderDTO.GetOrderEvent> UpsertOrderEvent(OrderDTO.PostOrderEvent orderEvent)
        {
            List<SqlParameter> parameters = new List<SqlParameter>();

            DataTable dtResult = new DataTable();

            try
            {

                #region Input Parameters

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@orderId",
                    SqlDbType = SqlDbType.Int,
                    Direction = ParameterDirection.Input,
                    IsNullable = false,
                    Value = orderEvent.OrderId

                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@eventType",
                    SqlDbType = SqlDbType.Int,
                    Direction = ParameterDirection.Input,
                    IsNullable = false,
                    Value = ((int)orderEvent.EventType)

                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@message",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    IsNullable = true,
                    Value = orderEvent.EventMessage
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@creator",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    IsNullable = false,
                    Value = orderEvent.Creator
                });

                #endregion

                #region Output Parameters

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@O_NewId",
                    SqlDbType = SqlDbType.VarChar,
                    Size = 64,
                    Direction = ParameterDirection.Output,
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@O_ErrorNumber",
                    SqlDbType = SqlDbType.Int,
                    Direction = ParameterDirection.Output
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@O_ErrorSeverity",
                    SqlDbType = SqlDbType.Int,
                    Direction = ParameterDirection.Output
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@O_ErrorState",
                    SqlDbType = SqlDbType.Int,
                    Direction = ParameterDirection.Output
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@O_ErrorLine",
                    SqlDbType = SqlDbType.Int,
                    Direction = ParameterDirection.Output
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@O_ErrorMessage",
                    SqlDbType = SqlDbType.NVarChar,
                    Size = 2048,
                    Direction = ParameterDirection.Output

                });

                #endregion

                using (SqlConnection sqlConnection = new SqlConnection(connectionString: _config["ConnectionStrings:OWDDB"]))
                {
                    SqlDataAdapter sqlData = new SqlDataAdapter();
                    SqlCommand cmdSql = new SqlCommand();
                    cmdSql.CommandType = CommandType.StoredProcedure;
                    cmdSql.CommandText = "dbo.p_portal_order_event_create";

                    cmdSql.Parameters.AddRange(parameters.ToArray());

                    sqlConnection.Open();
                    cmdSql.Connection = sqlConnection;

                    sqlData.SelectCommand = cmdSql;
                    sqlData.Fill(dtResult);

                    sqlConnection.Close();
                }

                if (string.IsNullOrEmpty(parameters.Find(p => p.ParameterName.Equals("@O_ErrorMessage")).Value.ToString()).Equals(false))
                {
                    throw KnownErrors.FromStoredProcedure(parameters.Find(p => p.ParameterName.Equals("@O_ErrorMessage")).Value.ToString()!);
                }

                StringBuilder sbResult = new StringBuilder();

                foreach (DataRow row in dtResult.Rows)
                {
                    sbResult.Append(row[0].ToString());
                }

                OrderDTO.GetOrderEvent result = JsonSerializer.Deserialize<OrderDTO.GetOrderEvent>(sbResult.ToString());

                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// Update the existing order. At the moment, update 8 fields: Carrier, Carrier Billing, Declared Value, AES ITN, Information Tax and Duty, Request Saturday Delivery, Request Signature Confirmation, Bypass AVS.
        /// </summary>
        /// <param name="updateOrder"></param>
        /// <returns></returns>
        public async Task<OrderDTO.GetOrder> UpdateOrder(int orderId, UpdateOrderDTO.UpdateOrder orderUpdate)
        {
            DataTable dtResult = new DataTable();

            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>();
                #region Create SQL Parameters

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@orderId",
                    SqlDbType = SqlDbType.Int,
                    Direction = ParameterDirection.Input,
                    Value = orderId
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@carrier",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.Carrier
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@carrierReferenceNumber",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.CarrierReferenceNumber
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@shipPaymentType",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.ShipPaymentType
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@declaredValue",
                    SqlDbType = SqlDbType.Int,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.DeclaredValue
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@aesItn",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.AESItn
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@dutyAndTaxes",
                    SqlDbType = SqlDbType.Decimal,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.DutyAndTaxes
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@requestSaturdayDelivery",
                    SqlDbType = SqlDbType.Bit,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.RequestSaturdayDelivery
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@requestSignatureConfirmation",
                    SqlDbType = SqlDbType.Bit,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.RequestSignatureConfirmation
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@avsOveride",
                    SqlDbType = SqlDbType.Bit,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.avsOveride
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@shipAccount",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.ShipAccount
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@billingFirstName",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.billing?.BillingFirstName
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@billingLastName",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.billing?.BillingLastName
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@billingCompany",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.billing?.BillingCompany
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@billingAddress1",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.billing?.BillingAddress1
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@billingAddress2",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.billing?.BillingAddress2
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@billingCity",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.billing?.BillingCity
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@billingState",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.billing?.BillingState
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@billingZip",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.billing?.BillingZip
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@billingCountry",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.billing?.BillingCountry
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@billingPhone",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.billing?.BillingPhone
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@billingEmail",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.billing?.BillingEmail
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@shippingFirstName",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.shipping?.ShippingFirstName
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@shippingLastName",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.shipping?.ShippingLastName
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@shippingCompanyName",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.shipping?.ShippingCompanyName
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@shippingAddress1",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.shipping?.ShippingAddress1
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@shippingAddress2",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.shipping?.ShippingAddress2
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@shippingCity",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.shipping?.ShippingCity
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@shippingState",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.shipping?.ShippingState
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@shippingZip",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.shipping?.ShippingZip
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@shippingCountry",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.shipping?.ShippingCountry
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@shippingPhone",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.shipping?.ShippingPhone
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@shippingEmail",
                    SqlDbType = SqlDbType.VarChar,
                    Direction = ParameterDirection.Input,
                    Value = orderUpdate.shipping?.ShippingEmail
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@return_json_object",
                    SqlDbType = SqlDbType.Bit,
                    Direction = ParameterDirection.Input,
                    Value = 1
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@O_NewId",
                    SqlDbType = SqlDbType.VarChar,
                    Size = 64,
                    Direction = ParameterDirection.Output,
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@O_ErrorNumber",
                    SqlDbType = SqlDbType.Int,
                    Direction = ParameterDirection.Output
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@O_ErrorSeverity",
                    SqlDbType = SqlDbType.Int,
                    Direction = ParameterDirection.Output
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@O_ErrorState",
                    SqlDbType = SqlDbType.Int,
                    Direction = ParameterDirection.Output
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@O_ErrorLine",
                    SqlDbType = SqlDbType.Int,
                    Direction = ParameterDirection.Output
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "@O_ErrorMessage",
                    SqlDbType = SqlDbType.NVarChar,
                    Size = 2048,
                    Direction = ParameterDirection.Output
                });

                #endregion

                using (SqlConnection sqlConnection = new SqlConnection(_config["ConnectionStrings:OWDDB"]))
                {
                    SqlDataAdapter sqlData = new SqlDataAdapter();
                    SqlCommand cmdSql = new SqlCommand();

                    cmdSql.CommandType = CommandType.StoredProcedure;
                    cmdSql.CommandText = "dbo.p_portal_order_update";
                    cmdSql.Connection = sqlConnection;
                    cmdSql.Parameters.AddRange(parameters.ToArray());

                    await sqlConnection.OpenAsync();

                    sqlData.SelectCommand = cmdSql;
                    sqlData.Fill(dtResult);

                    sqlConnection.Close();
                }

                if (string.IsNullOrEmpty(parameters.Find(p => p.ParameterName.Equals("@O_ErrorMessage")).Value.ToString()).Equals(false))
                {
                    throw KnownErrors.FromStoredProcedure(parameters.Find(p => p.ParameterName.Equals("@O_ErrorMessage")).Value.ToString()!);
                }

                StringBuilder sbResult = new StringBuilder();

                foreach (DataRow row in dtResult.Rows)
                {
                    sbResult.Append(row[0].ToString());
                }

                var orderSchema = JsonSerializer.Deserialize<OrderSchema.Order>(sbResult.ToString());
                return _mapper.Map<OrderDTO.GetOrder>(orderSchema);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
