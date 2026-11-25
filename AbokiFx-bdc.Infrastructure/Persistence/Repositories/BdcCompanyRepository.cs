using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;

namespace AbokiFx_bdc.Infrastructure.Persistence.Repositories
{
    public class BdcCompanyRepository : GenericRepository<BdcCompany>, IBdcCompanyRepository
    {
        public BdcCompanyRepository(AbokiFxContext context) : base(context)
        {
        }

        public async Task<BdcCompany?> GetByEmailAsync(string email)
        {
            return await _dbSet
                .Include(c => c.Users)
                .Include(c => c.Documents)
                .FirstOrDefaultAsync(c => c.OfficialEmail.ToLower() == email.Trim().ToLower());
        }

        public async Task<BdcCompany?> GetWithDetailsAsync(string companyId)
        {
            return await _dbSet
                .Include(c => c.Users)
                .Include(c => c.Documents)
                .FirstOrDefaultAsync(c => c.Id == companyId);
        }

        public async Task<bool> ExistsByNameAsync(string companyName)
        {
            return await _dbSet.AnyAsync(c => c.CompanyName.ToLower() == companyName.Trim().ToLower());
        }

        public async Task<bool> ExistsByEmailAsync(string email)
        {
            return await _dbSet.AnyAsync(c => c.OfficialEmail.ToLower() == email.Trim().ToLower());
        }
    }
}
