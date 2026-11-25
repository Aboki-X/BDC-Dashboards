using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.SharedKernel;

namespace AbokiFx_bdc.Domain.Contracts
{
    public interface ITransactionRepository : IGenericRepository<Transaction>
    {
        Task<IQueryable<Transaction>> GetAllTransactionsAsync();
        Task<IQueryable<Transaction>> GetUserTransactionsAsync(string userId);
        Task<Transaction> GetByReferenceAsync(string reference);
    }
}
