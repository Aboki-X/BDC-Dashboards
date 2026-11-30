using AbokiFx_bdc.Application.Dto;

namespace AbokiFx_bdc.Application.Contracts
{
    public interface ILocationService
    {
        Task<ResponseDto<List<NigeriaStateDto>>> GetAllStatesAsync();
        Task<ResponseDto<NigeriaStateDto>> AddStateAsync(SaveNigeriaStateDto dto);
        Task<ResponseDto<NigeriaStateDto>> UpdateStateAsync(int id, SaveNigeriaStateDto dto);
        Task<ResponseDto<string>> DeleteStateAsync(int id);
    }
}
