using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace AbokiFx_bdc.Infrastructure.Persistence.Repositories
{
    public class QoreApiLogRepository : GenericRepository<QoreApiLog>, IQoreApiLogRepository
    {
        public QoreApiLogRepository(AbokiFxContext context) : base(context) { }

        public async Task<List<QoreApiLog>> GetLogsByEndpointAsync(string endpoint)
        {
            try
            {
                _logger.Information("Fetching Qore API logs for endpoint: {Endpoint}", endpoint);
                return await _dbSet.Where(l => l.Endpoint == endpoint).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching Qore API logs for endpoint: {Endpoint}", endpoint);
                throw;
            }
        }

        public async Task<List<QoreApiLog>> GetLogsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                _logger.Information("Fetching Qore API logs from {StartDate} to {EndDate}", startDate, endDate);
                return await _dbSet.Where(l => l.CreatedAt >= startDate && l.CreatedAt <= endDate).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching Qore API logs by date range");
                throw;
            }
        }

        public async Task<List<QoreApiLog>> GetFailedLogsAsync()
        {
            try
            {
                _logger.Information("Fetching failed Qore API logs");
                return await _dbSet.Where(l => l.IsSuccess == false).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching failed Qore API logs");
                throw;
            }
        }

        public async Task<QoreApiLog?> GetByCorrelationIdAsync(string correlationId)
        {
            try
            {
                _logger.Information("Fetching Qore API log by correlation ID: {CorrelationId}", correlationId);
                return await _dbSet.FirstOrDefaultAsync(l => l.CorrelationId == correlationId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching Qore API log by correlation ID: {CorrelationId}", correlationId);
                throw;
            }
        }
    }
}
