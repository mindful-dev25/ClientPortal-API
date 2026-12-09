using AutoMapper;
using ClientPortal_API.Data.v1;
using ClientPortal_API.DTOs.v1.Asn;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.Json;
using ClientPortal_API.Schemas.v1;
using ClientPortal_API.Utility.v1;
using Microsoft.Extensions.Caching.Memory;
using System.Text;
using static ClientPortal_API.Schemas.v1.Dashboard;

namespace ClientPortal_API.Services.v1.Asn
{
    public class AsnService : IAsnService
    {
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly ILogger<IAsnService> _log;
        private readonly IMemoryCache _cache;
        private readonly ICacheInvalidator _cacheInvalidator;

        private readonly DataContext _context;
        public AsnService(IMapper mapper, DataContext context, IConfiguration config, ILogger<IAsnService> log, IMemoryCache cache, ICacheInvalidator cacheInvalidator)
        {
            _mapper = mapper;
            _context = context;
            _config = config;
            _log = log;
            _cache = cache;
            _cacheInvalidator = cacheInvalidator;
        }

        /// <summary>
        /// Retrieve the Asn for a given Asn Id
        /// </summary>
        /// <param name="asnId"></param>
        /// <returns></returns>
        public async Task<AsnDTO.GetAsn> GetAsnById(int asnId)
        {
            DataTable dtResult = new DataTable();

            using (SqlConnection sqlConnection = new SqlConnection(_config["ConnectionStrings:OWDDB"]))
            {
                SqlCommand cmdSql = new SqlCommand("dbo.p_portal_get_asn_by_id_json", sqlConnection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmdSql.Parameters.AddWithValue("@asnId", asnId);

                await sqlConnection.OpenAsync();

                SqlDataAdapter sqlData = new SqlDataAdapter(cmdSql);
                int resultRows = sqlData.Fill(dtResult);

                if (resultRows > 0)
                {
                    var schema = JsonSerializer.Deserialize<AsnSchema.Asn>(DbUtility.getStringFromDataTable(dtResult));
                    return _mapper.Map<AsnDTO.GetAsn>(schema);
                }
            }

            return new AsnDTO.GetAsn { };
        }

        /// <summary>
        /// Create or Update an ASN object
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="updateAsn"></param>
        /// <param name="id">ASN ID</param>
        /// <returns></returns>
        public async Task<AsnDTO.GetAsn> UpsertAsnAsync(int clientId, AsnDTO.UpdateAsn updateAsn, int? id = null)
        {
            DataTable dtResult = new DataTable();

            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>()
                {
                    new SqlParameter("@clientId", clientId),
                    new SqlParameter("@clientRef", updateAsn.ClientRef),
                    new SqlParameter("@clientPo", updateAsn.ClientPo),
                    new SqlParameter("@shipperName", updateAsn.ShipperName),
                    new SqlParameter("@expectedDate", updateAsn.ExpectedDate),
                    new SqlParameter("@carrier", updateAsn.Carrier),
                    new SqlParameter("@notes", updateAsn.Notes),
                    new SqlParameter("@cartonCount", updateAsn.CartonCount),
                    new SqlParameter("@palletCount", updateAsn.PalletCount),
                    new SqlParameter("@isAutorelease", updateAsn.IsAutorelease),
                    new SqlParameter("@status", updateAsn.Status),
                    new SqlParameter("@receiveCount", updateAsn.ReceiveCount),
                    new SqlParameter("@hasBlind", updateAsn.HasBlind),
                    new SqlParameter("@facilityCode", updateAsn.FacilityCode),
                    new SqlParameter("@groupName", updateAsn.GroupName),
                    new SqlParameter("@hasOwdLabels", updateAsn.HasOwdLabels),
                    new SqlParameter("@createdBy", updateAsn.CreatedBy),
                    new SqlParameter()
                    {
                        ParameterName = "@return_json_object",
                        SqlDbType = SqlDbType.Bit,
                        Direction = ParameterDirection.Input,
                        Value = 1
                    },
                    new SqlParameter()
                    {
                        ParameterName = "@O_NewId",
                        SqlDbType = SqlDbType.VarChar,
                        Size = 64,
                        Direction = ParameterDirection.Output,
                    },
                    new SqlParameter()
                    {
                        ParameterName = "@O_ErrorNumber",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.Output
                    },
                    new SqlParameter()
                    {
                        ParameterName = "@O_ErrorSeverity",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.Output
                    },
                    new SqlParameter()
                    {
                        ParameterName = "@O_ErrorState",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.Output
                    },
                    new SqlParameter()
                    {
                        ParameterName = "@O_ErrorLine",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.Output
                    },
                    new SqlParameter()
                    {
                        ParameterName = "@O_ErrorMessage",
                        SqlDbType = SqlDbType.NVarChar,
                        Size = 2048,
                        Direction = ParameterDirection.Output
                    }
                };

                if (id != null)
                {
                    parameters.Add(new SqlParameter("@id", id));
                }

                using (SqlConnection sqlConnection = new SqlConnection(_config["ConnectionStrings:OWDDB"]))
                {
                    SqlDataAdapter sqlData = new SqlDataAdapter();
                    SqlCommand cmdSql = new SqlCommand();
                    
                    cmdSql.CommandType = CommandType.StoredProcedure;
                    cmdSql.CommandText = "dbo.p_portal_asn_create_update";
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

                _log.LogInformation($"Removing ASN cache for client id: {clientId}");
                _cache.InvalidateAsnData(_cacheInvalidator, clientId);

                StringBuilder sbResult = new StringBuilder();

                foreach (DataRow row in dtResult.Rows)
                {
                    sbResult.Append(row[0].ToString());
                }

                var schema = JsonSerializer.Deserialize<AsnSchema.Asn>(sbResult.ToString());
                return _mapper.Map<AsnDTO.GetAsn>(schema);

            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// Create or Update an Item on an ASN
        /// </summary>
        /// <param name="updateAsnItem">ASN ITEM PAYLOAD</param>
        /// <param name="clientId">CLIENT ID: Used to check if the inventory item (SKU) belongs to the client</param>
        /// <param name="asnId">ASN ID</param>
        /// <param name="id">ASN ITEM ID</param>
        /// <returns></returns>
        public async Task<AsnDTO.AsnItem> UpsertAsnItemAsync(AsnDTO.UpdateAsnItem updateAsnItem, int clientId, int asnId, int? id = null)
        {
            DataTable dtResult = new DataTable();

            try
            {
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter(@"asnId", asnId),
                    new SqlParameter(@"sku", updateAsnItem.sku),
                    new SqlParameter(@"title", updateAsnItem.title),
                    new SqlParameter(@"unit", updateAsnItem.unit),
                    new SqlParameter(@"description", updateAsnItem.description),
                    new SqlParameter(@"clientId", clientId),
                    new SqlParameter()
                    {
                        ParameterName = "@return_json_object",
                        SqlDbType = SqlDbType.Bit,
                        Direction = ParameterDirection.Input,
                        Value = 1
                    },
                    new SqlParameter()
                    {
                        ParameterName = "@O_ErrorNumber",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.Output
                    },
                    new SqlParameter()
                    {
                        ParameterName = "@O_ErrorSeverity",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.Output
                    },
                    new SqlParameter()
                    {
                        ParameterName = "@O_ErrorState",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.Output
                    },
                    new SqlParameter()
                    {
                        ParameterName = "@O_ErrorLine",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.Output
                    },
                    new SqlParameter()
                    {
                        ParameterName = "@O_ErrorMessage",
                        SqlDbType = SqlDbType.NVarChar,
                        Size = 2048,
                        Direction = ParameterDirection.Output
                    }
                };

                if (id != null)
                {
                    parameters.Add(new SqlParameter("@id", id));
                }

                using (SqlConnection sqlConnection = new SqlConnection(_config["ConnectionStrings:OWDDB"]))
                {
                    SqlDataAdapter sqlData = new SqlDataAdapter();
                    SqlCommand cmdSql = new SqlCommand();
                    
                    cmdSql.CommandType = CommandType.StoredProcedure;
                    cmdSql.CommandText = "dbo.p_portal_asn_item_create_update";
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

                var schema = JsonSerializer.Deserialize<AsnSchema.AsnItem>(sbResult.ToString());
                return _mapper.Map<AsnDTO.AsnItem>(schema);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task DeleteAsnItemAsync(int id)
        {
            try
            {
                var parameters = new List<SqlParameter> {
                    new SqlParameter("@id", id),
                    new SqlParameter()
                    {
                        ParameterName = "@O_ErrorNumber",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.Output
                    },
                    new SqlParameter()
                    {
                        ParameterName = "@O_ErrorSeverity",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.Output
                    },
                    new SqlParameter()
                    {
                        ParameterName = "@O_ErrorState",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.Output
                    },
                    new SqlParameter()
                    {
                        ParameterName = "@O_ErrorLine",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.Output
                    },
                    new SqlParameter()
                    {
                        ParameterName = "@O_ErrorMessage",
                        SqlDbType = SqlDbType.NVarChar,
                        Size = 2048,
                        Direction = ParameterDirection.Output
                    }
                };

                using (SqlConnection sqlConnection = new SqlConnection(_config["ConnectionStrings:OWDDB"]))
                {
                    SqlCommand cmdSql = new SqlCommand("dbo.p_portal_asn_item_delete", sqlConnection);
                    cmdSql.CommandType = CommandType.StoredProcedure;
                    cmdSql.Parameters.AddRange(parameters.ToArray());

                    await sqlConnection.OpenAsync();
                    cmdSql.ExecuteNonQuery();
                    sqlConnection.Close();
                }

                if (string.IsNullOrEmpty(parameters.Find(p => p.ParameterName.Equals("@O_ErrorMessage")).Value.ToString()).Equals(false))
                {
                    throw KnownErrors.FromStoredProcedure(parameters.Find(p => p.ParameterName.Equals("@O_ErrorMessage")).Value.ToString()!);
                }

            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// Deactivate an ASN
        /// </summary>
        /// <param name="clientId">Used to clear user cache</param>
        /// <param name="id">ASN ID</param>
        /// <returns></returns>
        public async Task DeactivateAsnAsync(int clientId, int id)
        {
            try
            {
                var parameters = new List<SqlParameter> {
                    new SqlParameter("@id", id),
                    new SqlParameter()
                    {
                        ParameterName = "@O_ErrorNumber",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.Output
                    },
                    new SqlParameter()
                    {
                        ParameterName = "@O_ErrorSeverity",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.Output
                    },
                    new SqlParameter()
                    {
                        ParameterName = "@O_ErrorState",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.Output
                    },
                    new SqlParameter()
                    {
                        ParameterName = "@O_ErrorLine",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.Output
                    },
                    new SqlParameter()
                    {
                        ParameterName = "@O_ErrorMessage",
                        SqlDbType = SqlDbType.NVarChar,
                        Size = 2048,
                        Direction = ParameterDirection.Output
                    }
                };

                using (SqlConnection sqlConnection = new SqlConnection(_config["ConnectionStrings:OWDDB"]))
                {
                    SqlCommand cmdSql = new SqlCommand("dbo.p_portal_asn_deactivate", sqlConnection);
                    cmdSql.CommandType = CommandType.StoredProcedure;
                    cmdSql.Parameters.AddRange(parameters.ToArray());

                    await sqlConnection.OpenAsync();
                    cmdSql.ExecuteNonQuery();
                    sqlConnection.Close();
                }

                if (string.IsNullOrEmpty(parameters.Find(p => p.ParameterName.Equals("@O_ErrorMessage")).Value.ToString()).Equals(false))
                {
                    throw KnownErrors.FromStoredProcedure(parameters.Find(p => p.ParameterName.Equals("@O_ErrorMessage")).Value.ToString()!);
                }

                _log.LogInformation($"Removing ASN cache for client id: {clientId}");
                _cache.InvalidateAsnData(_cacheInvalidator, clientId);

            }
            catch(Exception ex)
            {
                throw;
            }
        }


        public async Task DeleteAsnItems(int asnId)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_config["ConnectionStrings:OWDDB"]))
            using (SqlCommand cmdSql = new SqlCommand("dbo.p_portal_delete_asn_items", sqlConnection))
            {
                cmdSql.CommandType = CommandType.StoredProcedure;
                cmdSql.Parameters.AddWithValue("asnId", asnId);

                await sqlConnection.OpenAsync();
                await cmdSql.ExecuteNonQueryAsync();
            }
        }

        public async Task BulkImportAsnItems(int asnId, AsnDTO.BulkImportAsnItems payload)
        {
            List<SqlParameter> parameters = new List<SqlParameter>();

            DbUtility.AddIntParameter(parameters, "@asnId", asnId);
            DbUtility.AddStringParameter(parameters, "@details", payload.details);

            using (SqlConnection sqlConnection = new SqlConnection(_config["ConnectionStrings:OWDDB"]))
            using (SqlCommand cmdSql = new SqlCommand("dbo.p_portal_bulk_import_asn_items", sqlConnection))
            {
                cmdSql.CommandType = CommandType.StoredProcedure;
                cmdSql.Parameters.AddRange(parameters.ToArray());

                await sqlConnection.OpenAsync();
                await cmdSql.ExecuteNonQueryAsync();
            }
        }

        /// <summary>
        /// Clones an ASN record using an ASN ID
        /// </summary>
        /// <param name="clientId">Used to clear user cache</param>
        /// <param name="username">Used to update the created by field</param>
        /// <param name="id">ASN ID</param>
        /// <param name="isBlind">A Flag to indicate if the items should be cloned as well</param>
        /// <returns></returns>
        public async Task<AsnDTO.GetAsn> CloneAsnAsync(int clientId, string username, int id, bool isBlind)
        {
            DataTable dtResult = new DataTable();

            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>()
                {
                    new SqlParameter("@id", id),
                    new SqlParameter("@isBlind", isBlind),
                    new SqlParameter("@createdBy", username),
                    new SqlParameter()
                    {
                        ParameterName = "@return_json_object",
                        SqlDbType = SqlDbType.Bit,
                        Direction = ParameterDirection.Input,
                        Value = 1
                    },
                    new SqlParameter()
                    {
                        ParameterName = "@O_NewId",
                        SqlDbType = SqlDbType.VarChar,
                        Size = 64,
                        Direction = ParameterDirection.Output,
                    },
                    new SqlParameter()
                    {
                        ParameterName = "@O_ErrorNumber",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.Output
                    },
                    new SqlParameter()
                    {
                        ParameterName = "@O_ErrorSeverity",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.Output
                    },
                    new SqlParameter()
                    {
                        ParameterName = "@O_ErrorState",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.Output
                    },
                    new SqlParameter()
                    {
                        ParameterName = "@O_ErrorLine",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.Output
                    },
                    new SqlParameter()
                    {
                        ParameterName = "@O_ErrorMessage",
                        SqlDbType = SqlDbType.NVarChar,
                        Size = 2048,
                        Direction = ParameterDirection.Output
                    }
                };

                using (SqlConnection sqlConnection = new SqlConnection(_config["ConnectionStrings:OWDDB"]))
                {
                    SqlDataAdapter sqlData = new SqlDataAdapter();
                    SqlCommand cmdSql = new SqlCommand();

                    cmdSql.CommandType = CommandType.StoredProcedure;
                    cmdSql.CommandText = "dbo.p_portal_asn_clone";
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

                _log.LogInformation($"Removing ASN cache for client id: {clientId}");
                _cache.InvalidateAsnData(_cacheInvalidator, clientId);

                StringBuilder sbResult = new StringBuilder();

                foreach (DataRow row in dtResult.Rows)
                {
                    sbResult.Append(row[0].ToString());
                }

                var schema = JsonSerializer.Deserialize<AsnSchema.Asn>(sbResult.ToString());
                return _mapper.Map<AsnDTO.GetAsn>(schema);

            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
