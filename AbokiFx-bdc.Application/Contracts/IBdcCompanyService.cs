using AbokiFx_bdc.Application.Dto;

namespace AbokiFx_bdc.Application.Contracts
{
    public interface IBdcCompanyService
    {
        Task<ResponseDto<BdcDashboardStatusDto>> GetDashboardStatusAsync(string userId);
        Task<ResponseDto<BdcDashboardStatusDto>> CompleteFullRegistrationAsync(string userId, CompleteFullRegistrationDto dto);
        Task<ResponseDto<BdcDocumentDto>> UploadDocumentAsync(string userId, UploadBdcDocumentDto dto);
        Task<ResponseDto<List<BdcDocumentDto>>> GetCompanyDocumentsAsync(string userId);

        // Platform Admin review operations
        Task<ResponseDto<List<BdcCompanySummaryDto>>> GetAllBdcCompaniesAsync(int page = 1, int pageSize = 20, string? status = null);
        Task<ResponseDto<BdcDashboardStatusDto>> GetBdcCompanyByIdAsync(string companyId);
        Task<ResponseDto<BdcDashboardStatusDto>> ReviewBdcApplicationAsync(string companyId, string adminUserId, BdcReviewDecisionDto dto);
        Task<ResponseDto<BdcDocumentDto>> ReviewBdcDocumentAsync(string companyId, string documentId, string adminUserId, DocumentReviewDecisionDto dto);

        // Sprint 2: BDC Onboarding Lifecycle, Branches, Directors & History
        Task<ResponseDto<BdcDashboardStatusDto>> UpdateDraftAsync(string userId, UpdateBdcDraftDto dto);
        Task<ResponseDto<BdcDashboardStatusDto>> SubmitApplicationAsync(string userId);
        Task<ResponseDto<BdcDashboardStatusDto>> RespondToAdditionalInfoAsync(string userId, RespondAdditionalInfoDto dto);
        Task<ResponseDto<List<BdcOnboardingHistoryDto>>> GetOwnHistoryAsync(string userId);
        Task<ResponseDto<BdcBranchDto>> AddBranchAsync(string userId, CreateBdcBranchDto dto);
        Task<ResponseDto<List<BdcBranchDto>>> GetOwnBranchesAsync(string userId);
        Task<ResponseDto<BdcDirectorDto>> AddDirectorAsync(string userId, CreateBdcDirectorDto dto);
        Task<ResponseDto<List<BdcDirectorDto>>> GetOwnDirectorsAsync(string userId);

        // Sprint 2: Admin Lifecycle, Activation & Suspension
        Task<ResponseDto<BdcDashboardStatusDto>> StartReviewAsync(string companyId, string adminUserId);
        Task<ResponseDto<BdcDashboardStatusDto>> RequestAdditionalInfoAsync(string companyId, string adminUserId, RequestAdditionalInfoDto dto);
        Task<ResponseDto<BdcDashboardStatusDto>> ActivateBdcAsync(string companyId, string adminUserId);
        Task<ResponseDto<BdcDashboardStatusDto>> SuspendBdcAsync(string companyId, string adminUserId, OperationalStatusActionDto dto);
        Task<ResponseDto<BdcDashboardStatusDto>> ReactivateBdcAsync(string companyId, string adminUserId, OperationalStatusActionDto dto);
        Task<ResponseDto<List<BdcOnboardingHistoryDto>>> GetCompanyHistoryAsync(string companyId);
        Task<ResponseDto<List<BdcBranchDto>>> GetCompanyBranchesAsync(string companyId);
        Task<ResponseDto<List<BdcDirectorDto>>> GetCompanyDirectorsAsync(string companyId);
    }
}
