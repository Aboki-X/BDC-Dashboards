using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Domain.Enums;

namespace AbokiFx_bdc.Domain.Contracts
{
    public interface IVerificationCodeRepository : IGenericRepository<VerificationCode>
    {
        Task<VerificationCode?> GetLatestValidCodeAsync(string email, VerificationPurpose purpose);
        Task InvalidatePreviousCodesAsync(string email, VerificationPurpose purpose);
    }
}
