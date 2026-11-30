using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace AbokiFx_bdc.Infrastructure.Persistence.Repositories
{
    public class PaystackApiLogRepository : GenericRepository<PaystackApiLog>, IPaystackApiLogRepository
    {
        public PaystackApiLogRepository(AbokiFxContext context) : base(context) { }

        public async Task<List<PaystackApiLog>> GetLogsByEndpointAsync(string endpoint)
        {
            try
            {
                _logger.Information("Fetching Paystack API logs for endpoint: {Endpoint}", endpoint);
                return await _dbSet.Where(l => l.Endpoint == endpoint).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching Paystack API logs for endpoint: {Endpoint}", endpoint);
                throw;
            }
        }

        public async Task<List<PaystackApiLog>> GetLogsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                _logger.Information("Fetching Paystack API logs from {StartDate} to {EndDate}", startDate, endDate);
                return await _dbSet.Where(l => l.CreatedAt >= startDate && l.CreatedAt <= endDate).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching Paystack API logs by date range");
                throw;
            }
        }

        public async Task<List<PaystackApiLog>> GetFailedLogsAsync()
        {
            try
            {
                _logger.Information("Fetching failed Paystack API logs");
                return await _dbSet.Where(l => l.IsSuccess == false).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching failed Paystack API logs");
                throw;
            }
        }

        public async Task<PaystackApiLog?> GetByCorrelationIdAsync(string correlationId)
        {
            try
            {
                _logger.Information("Fetching Paystack API log by correlation ID: {CorrelationId}", correlationId);
                return await _dbSet.FirstOrDefaultAsync(l => l.CorrelationId == correlationId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching Paystack API log by correlation ID: {CorrelationId}", correlationId);
                throw;
            }
        }
    }
}
