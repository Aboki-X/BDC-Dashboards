using AbokiFx_bdc.Application.Dto;

namespace AbokiFx_bdc.Application.Contracts
{
    public interface ILocationService
    {
        Task<ResponseDto<List<NigeriaStateDto>>> GetAllStatesAsync();
        Task<ResponseDto<NigeriaStateDto>> GetStateByIdAsync(int stateId);
        Task<ResponseDto<List<NigeriaLgaDto>>> GetLgasByStateIdAsync(int stateId);
    }
}
