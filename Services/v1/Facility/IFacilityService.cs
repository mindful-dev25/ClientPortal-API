using ClientPortal_API.DTOs.v1.Facility;

namespace ClientPortal_API.Services.v1.Facility
{
	public interface IFacilityService
	{
        Task<List<FacilityDTO.GetFacilities>> GetFacilities();
    }
}

