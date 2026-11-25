using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Domain.Contracts;
using Microsoft.Extensions.Logging;

namespace AbokiFx_bdc.Infrastructure.Services
{
    public class LocationService : ILocationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<LocationService> _logger;

        public LocationService(IUnitOfWork unitOfWork, ILogger<LocationService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ResponseDto<List<NigeriaStateDto>>> GetAllStatesAsync()
        {
            var states = await _unitOfWork.NigeriaLocations.GetAllStatesWithLgasAsync();
            var dtos = states.Select(s => new NigeriaStateDto
            {
                Id = s.Id,
                Name = s.Name,
                Code = s.Code,
                Capital = s.Capital,
                Lgas = s.Lgas.Select(l => new NigeriaLgaDto
                {
                    Id = l.Id,
                    StateId = l.StateId,
                    Name = l.Name
                }).OrderBy(l => l.Name).ToList()
            }).ToList();

            return ResponseDto<List<NigeriaStateDto>>.Success(dtos, "States retrieved successfully.");
        }

        public async Task<ResponseDto<NigeriaStateDto>> GetStateByIdAsync(int stateId)
        {
            var state = await _unitOfWork.NigeriaLocations.GetStateByIdAsync(stateId);
            if (state == null)
                return ResponseDto<NigeriaStateDto>.Fail("State not found.", 404);

            var dto = new NigeriaStateDto
            {
                Id = state.Id,
                Name = state.Name,
                Code = state.Code,
                Capital = state.Capital,
                Lgas = state.Lgas.Select(l => new NigeriaLgaDto
                {
                    Id = l.Id,
                    StateId = l.StateId,
                    Name = l.Name
                }).OrderBy(l => l.Name).ToList()
            };

            return ResponseDto<NigeriaStateDto>.Success(dto, "State retrieved successfully.");
        }

        public async Task<ResponseDto<List<NigeriaLgaDto>>> GetLgasByStateIdAsync(int stateId)
        {
            var lgas = await _unitOfWork.NigeriaLocations.GetLgasByStateIdAsync(stateId);
            var dtos = lgas.Select(l => new NigeriaLgaDto
            {
                Id = l.Id,
                StateId = l.StateId,
                Name = l.Name
            }).ToList();

            return ResponseDto<List<NigeriaLgaDto>>.Success(dtos, "LGAs retrieved successfully.");
        }
    }
}
