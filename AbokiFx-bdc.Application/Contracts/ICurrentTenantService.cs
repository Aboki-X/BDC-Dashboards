namespace AbokiFx_bdc.Application.Contracts
{
    public interface ICurrentTenantService
    {
        string? UserId { get; }
        string? BdcCompanyId { get; }
        IReadOnlyList<string> Roles { get; }
        bool IsPlatformAdmin { get; }
    }
}
