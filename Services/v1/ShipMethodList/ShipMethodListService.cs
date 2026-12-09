using AutoMapper;
using ClientPortal_API.Data.v1;
using ClientPortal_API.DTOs.v1.ShipMethodList;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;
using System.Data;
using System.Text.Json;
using System.Text;
using ClientPortal_API.Schemas.v1;

namespace ClientPortal_API.Services.v1.ShipMethodList
{
    public class ShipMethodListService : IShipMethodListService
    {
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly ILogger<IShipMethodListService> _log;

        private readonly DataContext _context;
        public ShipMethodListService(IMapper mapper, DataContext context, IConfiguration config, ILogger<IShipMethodListService> log)
        {
            _mapper = mapper;
            _context = context;
            _config = config;
            _log = log;
        }

        /// <summary>
        /// Retrieve the List for a given listName
        /// </summary>
        /// <param name="listName"></param>
        /// <returns></returns>
        public async Task<List<ShipMethodListDTO.GetShipMethodList>> GetShipMethodListByListName(string listName)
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
                    cmdSql.CommandText = "dbo.p_portal_get_ship_methods_json";
                                        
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

                    var shipMethodListSchema = JsonSerializer.Deserialize<List<ShipMethodListDTO.GetShipMethodList>>(sbResult.ToString());
                    var shipMethodListDTO = _mapper.Map<List<ShipMethodListDTO.GetShipMethodList>>(shipMethodListSchema);
                    return shipMethodListDTO;
                }
                else
                {
                    return new List<ShipMethodListDTO.GetShipMethodList> { };
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
