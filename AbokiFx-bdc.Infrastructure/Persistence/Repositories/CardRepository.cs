using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace AbokiFx_bdc.Infrastructure.Persistence.Repositories
{
    public class CardRepository : GenericRepository<Card>, ICardRepository
    {
        public CardRepository(AbokiFxContext context) : base(context) { }

        public async Task<Card?> GetByCardIdAsync(string id)
        {
            try
            {
                _logger.Information("Fetching card by ID: {CardId}", id);
                return await _dbSet.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching card by ID: {CardId}", id);
                throw;
            }
        }

        public async Task<Card?> GetBySudoCardIdAsync(string sudoCardId)
        {
            try
            {
                _logger.Information("Fetching card by SudoCardId: {SudoCardId}", sudoCardId);
                return await _dbSet.FirstOrDefaultAsync(c => c.SudoCardId == sudoCardId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching card by SudoCardId: {SudoCardId}", sudoCardId);
                throw;
            }
        }

        public async Task<Card?> GetByWalletIdAsync(string walletId)
        {
            try
            {
                _logger.Information("Fetching card by WalletId: {WalletId}", walletId);
                return await _dbSet.FirstOrDefaultAsync(c => c.WalletId == walletId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching card by WalletId: {WalletId}", walletId);
                throw;
            }
        }

        public async Task<IEnumerable<Card>> GetByUserIdAsync(string userId)
        {
            try
            {
                _logger.Information("Fetching cards for user: {UserId}", userId);
                return await _dbSet.Where(c => c.UserId == userId).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching cards for user: {UserId}", userId);
                throw;
            }
        }

        public async Task AddCardAsync(Card card)
        {
            try
            {
                _logger.Information("Adding new card with SudoCardId: {SudoCardId} for user: {UserId}", card.SudoCardId, card.UserId);
                await _dbSet.AddAsync(card);
                _logger.Information("Card successfully queued for addition: {CardId}", card.Id);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error adding card for user: {UserId}", card.UserId);
                throw;
            }
        }
    }
}
