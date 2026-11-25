using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Domain.Enums;

namespace AbokiFx_bdc.Domain.Contracts
{
    public interface IBdcDocumentRepository : IGenericRepository<BdcDocument>
    {
        Task<IEnumerable<BdcDocument>> GetByCompanyIdAsync(string companyId);
        Task<BdcDocument?> GetByCompanyAndTypeAsync(string companyId, DocumentType documentType);
        Task<bool> HasDocumentAsync(string companyId, DocumentType documentType);
    }
}
