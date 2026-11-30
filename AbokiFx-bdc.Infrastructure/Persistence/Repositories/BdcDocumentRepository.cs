using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Domain.Enums;
using AbokiFx_bdc.Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace AbokiFx_bdc.Infrastructure.Persistence.Repositories
{
    public class BdcDocumentRepository : GenericRepository<BdcDocument>, IBdcDocumentRepository
    {
        public BdcDocumentRepository(AbokiFxContext context) : base(context) { }

        public async Task<IEnumerable<BdcDocument>> GetByCompanyIdAsync(string companyId)
        {
            try
            {
                _logger.Information("Fetching BDC documents for company: {CompanyId}", companyId);
                return await _dbSet
                    .Where(d => d.BdcCompanyId == companyId)
                    .OrderByDescending(d => d.UploadedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching BDC documents for company: {CompanyId}", companyId);
                throw;
            }
        }

        public async Task<BdcDocument?> GetByCompanyAndTypeAsync(string companyId, DocumentType documentType)
        {
            try
            {
                _logger.Information("Fetching BDC document for company: {CompanyId}, Type: {DocumentType}", companyId, documentType);
                return await _dbSet
                    .Where(d => d.BdcCompanyId == companyId && d.DocumentType == documentType)
                    .OrderByDescending(d => d.UploadedAt)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching BDC document for company: {CompanyId}, Type: {DocumentType}", companyId, documentType);
                throw;
            }
        }

        public async Task<bool> HasDocumentAsync(string companyId, DocumentType documentType)
        {
            try
            {
                _logger.Information("Checking if company {CompanyId} has document of type {DocumentType}", companyId, documentType);
                return await _dbSet.AnyAsync(d => d.BdcCompanyId == companyId && d.DocumentType == documentType);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error checking document existence for company {CompanyId}, Type: {DocumentType}", companyId, documentType);
                throw;
            }
        }
    }
}
