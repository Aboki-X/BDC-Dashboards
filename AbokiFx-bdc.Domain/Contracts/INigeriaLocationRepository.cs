using AbokiFx_bdc.Domain.Entities;

namespace AbokiFx_bdc.Domain.Contracts
{
    public interface INigeriaLocationRepository
    {
        Task<List<NigeriaState>> GetAllStatesWithLgasAsync();
        Task<NigeriaState?> GetStateByIdAsync(int stateId);
        Task<NigeriaState?> GetStateByNameAsync(string stateName);
        Task<List<NigeriaLga>> GetLgasByStateIdAsync(int stateId);
    }
}
