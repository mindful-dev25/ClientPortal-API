using AutoMapper;
using ClientPortal_API.Data.v1;
using ClientPortal_API.DTOs.v1.Order;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;
using System.Data;
using System.Text.Json;
using System.Text;
using ClientPortal_API.Schemas.v1;
using ClientPortal_API.Services.v1.Inventory;
using ClientPortal_API.DTOs.v1.Inventory;

namespace ClientPortal_API.Services.v1.Inventory
{
    public class InventoryService : IInventoryService
    {
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly ILogger<IInventoryService> _log;

        private readonly DataContext _context;

        public InventoryService(IMapper mapper, DataContext context, IConfiguration config, ILogger<IInventoryService> log)
        {
            _mapper = mapper;
            _context = context;
            _config = config;
            _log = log;
        }

        public async Task DeactivateInventoryById(int inventoryId)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_config["ConnectionStrings:OWDDB"]))
            using (SqlCommand cmdSql = new SqlCommand("dbo.p_portal_deactivate_inventory_by_id", sqlConnection))
            {
                cmdSql.CommandType = CommandType.StoredProcedure;
                cmdSql.Parameters.AddWithValue("@inventoryId", inventoryId);

                await sqlConnection.OpenAsync().ConfigureAwait(false);
                await cmdSql.ExecuteNonQueryAsync().ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Retrieve the Inventory for a given Inventory Id
        /// </summary>
        /// <param name="inventoryId"></param>
        /// <returns></returns>
        public async Task<InventoryDTO.GetInventory> GetInventoryById(int inventoryId)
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
                    cmdSql.CommandText = "dbo.p_portal_get_inventory_by_id_json";

                    cmdSql.Parameters.Add(new SqlParameter()
                    {
                        ParameterName = "@inventoryId",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.Input,
                        IsNullable = false,
                        Value = inventoryId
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

                    var inventorySchema = JsonSerializer.Deserialize<InventorySchema.Inventory>(sbResult.ToString());
                    var inventoryDTO = _mapper.Map<InventoryDTO.GetInventory>(inventorySchema);
                    return inventoryDTO;
                }
                else
                {
                    return new InventoryDTO.GetInventory { };
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
