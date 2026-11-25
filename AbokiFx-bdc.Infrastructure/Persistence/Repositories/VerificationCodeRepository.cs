using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Domain.Enums;
using AbokiFx_bdc.Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;

namespace AbokiFx_bdc.Infrastructure.Persistence.Repositories
{
    public class VerificationCodeRepository : GenericRepository<VerificationCode>, IVerificationCodeRepository
    {
        public VerificationCodeRepository(AbokiFxContext context) : base(context)
        {
        }

        public async Task<VerificationCode?> GetLatestValidCodeAsync(string email, VerificationPurpose purpose)
        {
            var normalizedEmail = email.Trim().ToLower();
            return await _dbSet
                .Where(v => v.Email.ToLower() == normalizedEmail && v.Purpose == purpose && !v.IsUsed && v.ExpiresAt > DateTime.UtcNow)
                .OrderByDescending(v => v.CreatedAt)
                .FirstOrDefaultAsync();
        }

        public async Task InvalidatePreviousCodesAsync(string email, VerificationPurpose purpose)
        {
            var normalizedEmail = email.Trim().ToLower();
            var activeCodes = await _dbSet
                .Where(v => v.Email.ToLower() == normalizedEmail && v.Purpose == purpose && !v.IsUsed)
                .ToListAsync();

            foreach (var code in activeCodes)
            {
                code.IsUsed = true;
                code.UsedAt = DateTime.UtcNow;
            }
        }
    }
}
