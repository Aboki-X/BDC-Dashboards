using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Application.Dto;
using System.Collections.Concurrent;

namespace AbokiFx_bdc.Infrastructure.Integrations.Anchor
{
    /// <summary>
    /// Sandbox/test implementation of IAnchorApiService.
    /// Used when live Anchor API credentials are not configured.
    /// Never presents simulated activity as a live Anchor transaction.
    /// </summary>
    public class AnchorSandboxService : IAnchorApiService
    {
        private static readonly ConcurrentDictionary<string, AnchorAccountResult> _accounts = new();

        public Task<ResponseDto<AnchorAccountResult>> ProvisionNgnCollectionAccountAsync(
            string bdcCompanyId, string companyName, string email)
        {
            var account = _accounts.GetOrAdd(bdcCompanyId, id =>
            {
                var hash = Math.Abs(id.GetHashCode()).ToString("D10")[..10];
                return new AnchorAccountResult
                {
                    ProviderReference = $"ANC-SBX-{id[..Math.Min(8, id.Length)].ToUpperInvariant()}",
                    AccountNumber = hash,
                    AccountName = $"ABOKI/{companyName.ToUpperInvariant()}",
                    BankName = "Anchor Sandbox Bank",
                    Status = "Active",
                    ReportedBalance = 0m,
                    IsSandbox = true
                };
            });

            return Task.FromResult(ResponseDto<AnchorAccountResult>.Success(
                account, "Sandbox NGN collection account provisioned."));
        }

        public Task<ResponseDto<AnchorAccountResult>> GetAccountAsync(string providerReference)
        {
            var match = _accounts.Values.FirstOrDefault(a => a.ProviderReference == providerReference);
            if (match == null)
                return Task.FromResult(ResponseDto<AnchorAccountResult>.Fail("Anchor account not found.", 404));

            return Task.FromResult(ResponseDto<AnchorAccountResult>.Success(match, "Account retrieved."));
        }

        public Task<ResponseDto<decimal>> GetBalanceAsync(string providerReference)
        {
            var match = _accounts.Values.FirstOrDefault(a => a.ProviderReference == providerReference);
            if (match == null)
                return Task.FromResult(ResponseDto<decimal>.Fail("Anchor account not found.", 404));

            return Task.FromResult(ResponseDto<decimal>.Success(match.ReportedBalance, "Balance retrieved."));
        }
    }
}
