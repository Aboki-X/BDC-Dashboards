using AbokiFx_bdc.Application.Dto;

namespace AbokiFx_bdc.Application.Contracts
{
    public interface IQoreApiService
    {
        Task<BaseResponse<VerifyBVNDto>> ValidateBVN(string firstname, string lastname, string bvn);
        Task<BaseResponse<VerifyNINDto>> ValidateVNIN(string firstname, string lastname, string nin);
    }
}
