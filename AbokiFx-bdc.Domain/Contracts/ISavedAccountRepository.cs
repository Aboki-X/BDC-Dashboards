using AbokiFx_bdc.Domain.Entities;

namespace AbokiFx_bdc.Domain.Contracts
{
    public interface ISavedAccountRepository : IGenericRepository<SavedAccount>
    {
        Task<SavedAccount> GetByAccountNumberAndBankCodeAsync(string accountNumber, string bankCode, string userId);
        Task<SavedAccount> GetByUserIdAsync(string userId);
        Task<bool> ExistsAsync(string userId);
    }
}
