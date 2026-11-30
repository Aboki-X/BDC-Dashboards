using AbokiFx_bdc.Domain.Entities;

namespace AbokiFx_bdc.Domain.Contracts
{
    public interface INigeriaLocationRepository
    {
        Task<List<NigeriaState>> GetAllStatesAsync();
        Task<NigeriaState?> GetStateByIdAsync(int id);
        Task<NigeriaState?> GetStateByNameAsync(string stateName);
        Task AddStateAsync(NigeriaState state);
        void UpdateState(NigeriaState state);
        void DeleteState(NigeriaState state);
    }
}
