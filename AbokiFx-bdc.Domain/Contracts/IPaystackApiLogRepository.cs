using AbokiFx_bdc.Domain.Entities;

namespace AbokiFx_bdc.Domain.Contracts
{
    public interface IPaystackApiLogRepository : IGenericRepository<PaystackApiLog>
    {
        Task<List<PaystackApiLog>> GetLogsByEndpointAsync(string endpoint);
        Task<List<PaystackApiLog>> GetLogsByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<List<PaystackApiLog>> GetFailedLogsAsync();
        Task<PaystackApiLog> GetByCorrelationIdAsync(string correlationId);
    }
}
