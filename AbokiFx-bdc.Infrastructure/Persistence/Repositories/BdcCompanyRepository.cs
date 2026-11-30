using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace AbokiFx_bdc.Infrastructure.Persistence.Repositories
{
    public class BdcCompanyRepository : GenericRepository<BdcCompany>, IBdcCompanyRepository
    {
        public BdcCompanyRepository(AbokiFxContext context) : base(context) { }

        public async Task<BdcCompany?> GetByEmailAsync(string email)
        {
            try
            {
                var normalized = email.Trim().ToLower();
                _logger.Information("Fetching BDC company by official email: {Email}", normalized);
                return await _dbSet
                    .Include(c => c.Users)
                    .Include(c => c.Documents)
                    .Include(c => c.Wallets)
                    .FirstOrDefaultAsync(c => c.OfficialEmail.ToLower() == normalized);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching BDC company by official email: {Email}", email);
                throw;
            }
        }

        public async Task<BdcCompany?> GetWithDetailsAsync(string companyId)
        {
            try
            {
                _logger.Information("Fetching BDC company with full details: {CompanyId}", companyId);
                return await _dbSet
                    .Include(c => c.Users)
                    .Include(c => c.Documents)
                    .Include(c => c.Wallets)
                    .FirstOrDefaultAsync(c => c.Id == companyId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching BDC company details for company: {CompanyId}", companyId);
                throw;
            }
        }

        public async Task<bool> ExistsByNameAsync(string companyName)
        {
            try
            {
                var normalized = companyName.Trim().ToLower();
                _logger.Information("Checking existence of BDC company by name: {CompanyName}", normalized);
                return await _dbSet.AnyAsync(c => c.CompanyName.ToLower() == normalized);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error checking existence of BDC company by name: {CompanyName}", companyName);
                throw;
            }
        }

        public async Task<bool> ExistsByEmailAsync(string email)
        {
            try
            {
                var normalized = email.Trim().ToLower();
                _logger.Information("Checking existence of BDC company by email: {Email}", normalized);
                return await _dbSet.AnyAsync(c => c.OfficialEmail.ToLower() == normalized);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error checking existence of BDC company by email: {Email}", email);
                throw;
            }
        }
    }
}
