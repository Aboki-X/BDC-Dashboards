using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;

namespace AbokiFx_bdc.Infrastructure.Persistence.Repositories
{
    public class NigeriaLocationRepository : INigeriaLocationRepository
    {
        private readonly AbokiFxContext _context;

        public NigeriaLocationRepository(AbokiFxContext context)
        {
            _context = context;
        }

        public async Task<List<NigeriaState>> GetAllStatesWithLgasAsync()
        {
            return await _context.NigeriaStates
                .Include(s => s.Lgas)
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<NigeriaState?> GetStateByIdAsync(int stateId)
        {
            return await _context.NigeriaStates
                .Include(s => s.Lgas)
                .FirstOrDefaultAsync(s => s.Id == stateId);
        }

        public async Task<NigeriaState?> GetStateByNameAsync(string stateName)
        {
            return await _context.NigeriaStates
                .Include(s => s.Lgas)
                .FirstOrDefaultAsync(s => s.Name.ToLower() == stateName.Trim().ToLower());
        }

        public async Task<List<NigeriaLga>> GetLgasByStateIdAsync(int stateId)
        {
            return await _context.NigeriaLgas
                .Where(l => l.StateId == stateId)
                .OrderBy(l => l.Name)
                .ToListAsync();
        }
    }
}
