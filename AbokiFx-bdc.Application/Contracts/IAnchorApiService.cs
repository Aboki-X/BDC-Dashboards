using AbokiFx_bdc.Application.Dto;

namespace AbokiFx_bdc.Application.Contracts
{
    public class AnchorAccountResult
    {
        public string ProviderReference { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        public string Status { get; set; } = "Active";
        public decimal ReportedBalance { get; set; }
        public bool IsSandbox { get; set; }
    }

    public interface IAnchorApiService
    {
        Task<ResponseDto<AnchorAccountResult>> ProvisionNgnCollectionAccountAsync(string bdcCompanyId, string companyName, string email);
        Task<ResponseDto<AnchorAccountResult>> GetAccountAsync(string providerReference);
        Task<ResponseDto<decimal>> GetBalanceAsync(string providerReference);
    }
}
