using ClientPortal_API.DTOs.v1.Asn;

namespace ClientPortal_API.Services.v1.Asn
{
    public interface IAsnService
    {
        Task<AsnDTO.GetAsn> GetAsnById(int asnId);
        Task<AsnDTO.GetAsn> UpsertAsnAsync(int clientId, AsnDTO.UpdateAsn updateAsn, int? id = null);
        Task<AsnDTO.AsnItem> UpsertAsnItemAsync(AsnDTO.UpdateAsnItem updateAsnItem, int clientId, int asnId, int? id = null);
        Task DeleteAsnItemAsync(int id);
        Task DeactivateAsnAsync(int clientId, int id);
        Task DeleteAsnItems(int asnId);
        Task BulkImportAsnItems(int asnId, AsnDTO.BulkImportAsnItems payload);
        Task<AsnDTO.GetAsn> CloneAsnAsync(int clientId, string username, int id, bool isBlind);
    }
}