namespace AbokiFx_bdc.Application.Contracts
{
    public interface IAuditService
    {
        Task LogAsync(
            string action,
            string description,
            string? userId = null,
            string? bdcCompanyId = null,
            string? entityName = null,
            string? entityId = null,
            string outcome = "Success",
            string? metadata = null);
    }
}
