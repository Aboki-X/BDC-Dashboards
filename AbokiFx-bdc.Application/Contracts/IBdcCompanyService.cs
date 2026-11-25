using AbokiFx_bdc.Application.Dto;

namespace AbokiFx_bdc.Application.Contracts
{
    public interface IBdcCompanyService
    {
        Task<ResponseDto<BdcDashboardStatusDto>> GetDashboardStatusAsync(string userId);
        Task<ResponseDto<BdcDashboardStatusDto>> CompleteFullRegistrationAsync(string userId, CompleteFullRegistrationDto dto);
        Task<ResponseDto<BdcDocumentDto>> UploadDocumentAsync(string userId, UploadBdcDocumentDto dto);
        Task<ResponseDto<List<BdcDocumentDto>>> GetCompanyDocumentsAsync(string userId);
    }
}
