using System.Data;
using ClientPortal_API.Utility.v1;
using System.Text.Json;
using ClientPortal_API.DTOs.v1.Facility;
using Microsoft.Data.SqlClient;

namespace ClientPortal_API.Services.v1.Facility
{
	public class FacilityService : IFacilityService
    {
        private readonly IConfiguration _config;

        public FacilityService(IConfiguration config)
		{
            _config = config;
		}

        public async Task<List<FacilityDTO.GetFacilities>> GetFacilities()
        {
            DataTable dtResult = new DataTable();

            using (SqlConnection sqlConnection = new SqlConnection(_config["ConnectionStrings:OWDDB"]))
            using (SqlDataAdapter sqlData = new SqlDataAdapter())
            using (SqlCommand cmdSql = new SqlCommand("dbo.p_portal_get_facilities_json", sqlConnection))
            {
                await sqlConnection.OpenAsync();
                cmdSql.CommandType = CommandType.StoredProcedure;
                sqlData.SelectCommand = cmdSql;
                int resultRows = await Task.Run(() => sqlData.Fill(dtResult));

                if (resultRows > 0)
                {
                    var shipMethodListSchema = JsonSerializer.Deserialize<List<FacilityDTO.GetFacilities>>(DbUtility.getStringFromDataTable(dtResult));
                    return shipMethodListSchema ?? new List<FacilityDTO.GetFacilities>();
                }

                return new List<FacilityDTO.GetFacilities>();
            }
        }
    }
}

