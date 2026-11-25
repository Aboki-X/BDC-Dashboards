using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Domain.Enums;
using AbokiFx_bdc.Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;

namespace AbokiFx_bdc.Infrastructure.Persistence.Repositories
{
    public class BdcDocumentRepository : GenericRepository<BdcDocument>, IBdcDocumentRepository
    {
        public BdcDocumentRepository(AbokiFxContext context) : base(context)
        {
        }

        public async Task<IEnumerable<BdcDocument>> GetByCompanyIdAsync(string companyId)
        {
            return await _dbSet
                .Where(d => d.BdcCompanyId == companyId)
                .OrderByDescending(d => d.UploadedAt)
                .ToListAsync();
        }

        public async Task<BdcDocument?> GetByCompanyAndTypeAsync(string companyId, DocumentType documentType)
        {
            return await _dbSet
                .Where(d => d.BdcCompanyId == companyId && d.DocumentType == documentType)
                .OrderByDescending(d => d.UploadedAt)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> HasDocumentAsync(string companyId, DocumentType documentType)
        {
            return await _dbSet.AnyAsync(d => d.BdcCompanyId == companyId && d.DocumentType == documentType);
        }
    }
}
