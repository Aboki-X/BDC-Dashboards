using AbokiFx_bdc.Domain.Entities;

namespace AbokiFx_bdc.Domain.Contracts
{
    public interface IBdcCompanyRepository : IGenericRepository<BdcCompany>
    {
        Task<BdcCompany?> GetByEmailAsync(string email);
        Task<BdcCompany?> GetWithDetailsAsync(string companyId);
        Task<bool> ExistsByNameAsync(string companyName);
        Task<bool> ExistsByEmailAsync(string email);
    }
}
