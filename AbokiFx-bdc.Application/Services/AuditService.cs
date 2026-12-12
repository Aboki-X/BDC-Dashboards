using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Serilog;

namespace AbokiFx_bdc.Application.Services
{
    public class AuditService : IAuditService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger _logger;

        public AuditService(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
            _logger = Log.ForContext<AuditService>();
        }

        public async Task LogAsync(
            string action,
            string description,
            string? userId = null,
            string? bdcCompanyId = null,
            string? entityName = null,
            string? entityId = null,
            string outcome = "Success",
            string? metadata = null)
        {
            try
            {
                var ipAddress = _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString() ?? "unknown";

                var log = new UserActivityLog
                {
                    UserId = userId,
                    Action = action,
                    ActivityDescription = description,
                    BdcCompanyId = bdcCompanyId,
                    EntityName = entityName,
                    EntityId = entityId,
                    Outcome = outcome,
                    Metadata = metadata,
                    IpAddress = ipAddress,
                    CreatedAt = DateTime.UtcNow
                };

                await _unitOfWork.UserActivityLogs.AddAsync(log);
                await _unitOfWork.CommitAsync();
            }
            catch (Exception ex)
            {
                // Audit logging must not break primary business flows, but should be logged.
                _logger.Error(ex, "Failed to persist audit log for action {Action}", action);
            }
        }
    }
}
