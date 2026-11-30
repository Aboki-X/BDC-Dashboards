using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace AbokiFx_bdc.Infrastructure.Persistence.Repositories
{
    public class TransactionRepository : GenericRepository<Transaction>, ITransactionRepository
    {
        public TransactionRepository(AbokiFxContext context) : base(context) { }

        public Task<IQueryable<Transaction>> GetAllTransactionsAsync()
        {
            try
            {
                _logger.Information("Retrieving all transactions queryable");
                return Task.FromResult(_dbSet.AsQueryable());
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error retrieving all transactions queryable");
                throw;
            }
        }

        public Task<IQueryable<Transaction>> GetUserTransactionsAsync(string userId)
        {
            try
            {
                _logger.Information("Retrieving transactions queryable for user: {UserId}", userId);
                return Task.FromResult(_dbSet.Where(t => t.UserId == userId).AsQueryable());
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error retrieving transactions queryable for user: {UserId}", userId);
                throw;
            }
        }

        public async Task<Transaction?> GetByReferenceAsync(string reference)
        {
            try
            {
                _logger.Information("Fetching transaction by reference: {Reference}", reference);
                return await _dbSet.FirstOrDefaultAsync(t => t.Reference == reference);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching transaction by reference: {Reference}", reference);
                throw;
            }
        }
    }
}
