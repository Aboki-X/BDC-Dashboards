using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using Serilog;

namespace AbokiFx_bdc.Application.Services
{
    public class LocationService : ILocationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger _logger;

        public LocationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _logger = Log.ForContext<LocationService>();
        }

        public async Task<ResponseDto<List<NigeriaStateDto>>> GetAllStatesAsync()
        {
            try
            {
                _logger.Information("Fetching all configured Nigerian states");
                var states = await _unitOfWork.NigeriaLocations.GetAllStatesAsync();
                var dtos = states.Select(s => new NigeriaStateDto
                {
                    Id = s.Id,
                    Name = s.Name
                }).ToList();

                _logger.Information("Successfully retrieved {Count} Nigerian states", dtos.Count);
                return ResponseDto<List<NigeriaStateDto>>.Success(dtos, "States retrieved successfully.");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error occurred while fetching all Nigerian states");
                return ResponseDto<List<NigeriaStateDto>>.Fail("An error occurred while fetching states.", 500);
            }
        }

        public async Task<ResponseDto<NigeriaStateDto>> AddStateAsync(SaveNigeriaStateDto dto)
        {
            try
            {
                var name = dto.Name.Trim();
                var existing = await _unitOfWork.NigeriaLocations.GetStateByNameAsync(name);
                if (existing != null)
                {
                    _logger.Warning("State {StateName} already exists", name);
                    return ResponseDto<NigeriaStateDto>.Fail("State already exists.", 409);
                }

                var state = new NigeriaState { Name = name };
                await _unitOfWork.NigeriaLocations.AddStateAsync(state);
                await _unitOfWork.CommitAsync();

                _logger.Information("State {StateName} (ID: {StateId}) added successfully", state.Name, state.Id);
                return ResponseDto<NigeriaStateDto>.Success(
                    new NigeriaStateDto { Id = state.Id, Name = state.Name },
                    "State added successfully.",
                    201);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error occurred while adding state {StateName}", dto.Name);
                return ResponseDto<NigeriaStateDto>.Fail("An error occurred while adding the state.", 500);
            }
        }

        public async Task<ResponseDto<NigeriaStateDto>> UpdateStateAsync(int id, SaveNigeriaStateDto dto)
        {
            try
            {
                var state = await _unitOfWork.NigeriaLocations.GetStateByIdAsync(id);
                if (state == null)
                {
                    _logger.Warning("State not found for update: {StateId}", id);
                    return ResponseDto<NigeriaStateDto>.Fail("State not found.", 404);
                }

                var name = dto.Name.Trim();
                var duplicate = await _unitOfWork.NigeriaLocations.GetStateByNameAsync(name);
                if (duplicate != null && duplicate.Id != id)
                {
                    _logger.Warning("Duplicate state name {StateName} on update for ID {StateId}", name, id);
                    return ResponseDto<NigeriaStateDto>.Fail("Another state with this name already exists.", 409);
                }

                state.Name = name;
                _unitOfWork.NigeriaLocations.UpdateState(state);
                await _unitOfWork.CommitAsync();

                _logger.Information("State ID {StateId} updated to {StateName}", state.Id, state.Name);
                return ResponseDto<NigeriaStateDto>.Success(
                    new NigeriaStateDto { Id = state.Id, Name = state.Name },
                    "State updated successfully.");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error occurred while updating state ID: {StateId}", id);
                return ResponseDto<NigeriaStateDto>.Fail("An error occurred while updating the state.", 500);
            }
        }

        public async Task<ResponseDto<string>> DeleteStateAsync(int id)
        {
            try
            {
                var state = await _unitOfWork.NigeriaLocations.GetStateByIdAsync(id);
                if (state == null)
                {
                    _logger.Warning("State not found for deletion: {StateId}", id);
                    return ResponseDto<string>.Fail("State not found.", 404);
                }

                _unitOfWork.NigeriaLocations.DeleteState(state);
                await _unitOfWork.CommitAsync();

                _logger.Information("State ID {StateId} ({StateName}) deleted successfully", id, state.Name);
                return ResponseDto<string>.Success("Deleted", "State deleted successfully.");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error occurred while deleting state ID: {StateId}", id);
                return ResponseDto<string>.Fail("An error occurred while deleting the state.", 500);
            }
        }
    }
}
