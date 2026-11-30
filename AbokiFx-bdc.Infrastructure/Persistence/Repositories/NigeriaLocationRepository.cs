using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace AbokiFx_bdc.Infrastructure.Persistence.Repositories
{
    public class NigeriaLocationRepository : INigeriaLocationRepository
    {
        private readonly AbokiFxContext _context;
        private readonly ILogger _logger;

        public NigeriaLocationRepository(AbokiFxContext context)
        {
            _context = context;
            _logger = Log.ForContext<NigeriaLocationRepository>();
        }

        public async Task<List<NigeriaState>> GetAllStatesAsync()
        {
            try
            {
                _logger.Information("Fetching all configured Nigerian states");
                var states = await _context.NigeriaStates
                    .OrderBy(s => s.Name)
                    .ToListAsync();
                _logger.Information("Successfully retrieved {Count} Nigerian states", states.Count);
                return states;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching all Nigerian states");
                throw;
            }
        }

        public async Task<NigeriaState?> GetStateByIdAsync(int id)
        {
            try
            {
                _logger.Information("Fetching Nigerian state by ID: {StateId}", id);
                var state = await _context.NigeriaStates.FirstOrDefaultAsync(s => s.Id == id);
                if (state == null)
                    _logger.Warning("Nigerian state not found with ID: {StateId}", id);
                return state;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching Nigerian state by ID: {StateId}", id);
                throw;
            }
        }

        public async Task<NigeriaState?> GetStateByNameAsync(string stateName)
        {
            try
            {
                var normalized = stateName.Trim().ToLower();
                _logger.Information("Fetching Nigerian state by name: {StateName}", normalized);
                var state = await _context.NigeriaStates
                    .FirstOrDefaultAsync(s => s.Name.ToLower() == normalized);
                if (state == null)
                    _logger.Warning("Nigerian state not found with name: {StateName}", normalized);
                return state;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching Nigerian state by name: {StateName}", stateName);
                throw;
            }
        }

        public async Task AddStateAsync(NigeriaState state)
        {
            try
            {
                _logger.Information("Adding Nigerian state: {StateName}", state.Name);
                await _context.NigeriaStates.AddAsync(state);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error adding Nigerian state: {StateName}", state.Name);
                throw;
            }
        }

        public void UpdateState(NigeriaState state)
        {
            try
            {
                _logger.Information("Updating Nigerian state ID: {StateId}", state.Id);
                _context.NigeriaStates.Update(state);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error updating Nigerian state ID: {StateId}", state.Id);
                throw;
            }
        }

        public void DeleteState(NigeriaState state)
        {
            try
            {
                _logger.Information("Deleting Nigerian state ID: {StateId}", state.Id);
                _context.NigeriaStates.Remove(state);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error deleting Nigerian state ID: {StateId}", state.Id);
                throw;
            }
        }
    }
}
