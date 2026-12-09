using System;
using System.Text.Json.Serialization;

namespace ClientPortal_API.DTOs.v1.Facility
{
	public partial class FacilityDTO
	{
		public class GetFacilities
        {
            [JsonPropertyName("Code")]
            public string? Code { get; set; }
            [JsonPropertyName("Display")]
            public string? Display { get; set; }
        }
	}
}

