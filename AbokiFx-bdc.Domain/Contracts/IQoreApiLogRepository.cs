using AbokiFx_bdc.Domain.Entities;

namespace AbokiFx_bdc.Domain.Contracts
{
    public interface IQoreApiLogRepository : IGenericRepository<QoreApiLog>
    {
        Task<List<QoreApiLog>> GetLogsByEndpointAsync(string endpoint);
        Task<List<QoreApiLog>> GetLogsByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<List<QoreApiLog>> GetFailedLogsAsync();
        Task<QoreApiLog> GetByCorrelationIdAsync(string correlationId);
    }
}
