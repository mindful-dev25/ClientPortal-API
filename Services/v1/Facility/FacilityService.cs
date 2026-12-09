using System.Data;
using ClientPortal_API.Utility.v1;
using System.Text.Json;
using ClientPortal_API.DTOs.v1.Facility;
using Microsoft.Data.SqlClient;
using AutoMapper;

namespace ClientPortal_API.Services.v1.Facility
{
	public class FacilityService : IFacilityService
    {
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;

        public FacilityService(IMapper mapper, IConfiguration config)
		{
            _mapper = mapper;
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
                    return _mapper.Map<List<FacilityDTO.GetFacilities>>(shipMethodListSchema);
                }

                return new List<FacilityDTO.GetFacilities>();
            }
        }
    }
}

