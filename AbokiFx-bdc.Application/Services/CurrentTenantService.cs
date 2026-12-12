using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Domain.Constants;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace AbokiFx_bdc.Application.Services
{
    public class CurrentTenantService : ICurrentTenantService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentTenantService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string? UserId =>
            _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

        public string? BdcCompanyId =>
            _httpContextAccessor.HttpContext?.User?.FindFirstValue("CompanyId");

        public IReadOnlyList<string> Roles =>
            _httpContextAccessor.HttpContext?.User?.FindAll(ClaimTypes.Role)
                .Select(c => c.Value)
                .ToList() ?? new List<string>();

        public bool IsPlatformAdmin =>
            Roles.Contains(RoleConstants.Admin, StringComparer.OrdinalIgnoreCase);
    }
}
