using System.Collections.Generic;
using System.Threading.Tasks;
using AbokiFx_bdc.Domain.Entities;

namespace AbokiFx_bdc.Domain.Contracts
{
    public interface ICardRepository : IGenericRepository<Card>
    {
        Task<Card> GetByCardIdAsync(string id);
        Task<Card> GetBySudoCardIdAsync(string sudoCardId);
        Task<Card> GetByWalletIdAsync(string walletId);
        Task<IEnumerable<Card>> GetByUserIdAsync(string userId);
        Task AddCardAsync(Card card);
    }
}
