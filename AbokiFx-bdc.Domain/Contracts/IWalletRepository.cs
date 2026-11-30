using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Domain.Enums;

namespace AbokiFx_bdc.Domain.Contracts
{
    public interface IWalletRepository : IGenericRepository<Wallet>
    {
        Task<Wallet?> GetByWalletNumberAsync(string walletNumber);
        Task<IEnumerable<Wallet>> GetByCompanyIdAsync(string companyId);
        Task<Wallet?> GetCompanyWalletByCurrencyAsync(string companyId, string currency);
        Task UpdateWalletBalance(string walletId, decimal balance);
        Task UpdateWalletStatus(string walletId, Status status);
        Task AddWallet(Wallet wallet);
    }
}
