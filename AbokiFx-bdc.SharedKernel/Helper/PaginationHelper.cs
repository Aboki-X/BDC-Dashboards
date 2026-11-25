using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace AbokiFx_bdc.SharedKernel.Helper
{
    public static class PaginationHelper
    {
        public static async Task<PaginatedResponse<T>> CreateAsync<T>(
    IQueryable<T> source,
    int pageNumber,
    int pageSize,
    DateTime? startDate = null,
    DateTime? endDate = null,
    string message = "Data retrieved successfully")
    where T : class
        {
            try
            {
                // Try to apply date filtering dynamically
                if (startDate.HasValue || endDate.HasValue)
                {
                    var param = Expression.Parameter(typeof(T), "x");
                    var property = typeof(T).GetProperty("CreatedAt") ?? typeof(T).GetProperty("DateCreated");

                    if (property != null && property.PropertyType == typeof(DateTime))
                    {
                        if (startDate.HasValue)
                        {
                            var left = Expression.Property(param, property);
                            var right = Expression.Constant(startDate.Value);
                            var condition = Expression.GreaterThanOrEqual(left, right);
                            var lambda = Expression.Lambda<Func<T, bool>>(condition, param);
                            source = source.Where(lambda);
                        }

                        if (endDate.HasValue)
                        {
                            var left = Expression.Property(param, property);
                            var right = Expression.Constant(endDate.Value);
                            var condition = Expression.LessThanOrEqual(left, right);
                            var lambda = Expression.Lambda<Func<T, bool>>(condition, param);
                            source = source.Where(lambda);
                        }
                    }
                }

                var count = await source.CountAsync();
                var data = await source
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return new PaginatedResponse<T>
                {
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalRecords = count,
                    Data = data,
                    Message = message,
                    Succeeded = true,
                    Code = StatusCodes.Status200OK
                };
            }
            catch (Exception ex)
            {
                return Failure<T>($"An error occurred while paginating data: {ex.Message}");
            }
        }

        public static PaginatedResponse<T> Failure<T>(string message)
        {
            return new PaginatedResponse<T>
            {
                Succeeded = false,
                Message = message,
                Data = new List<T>(),
                TotalRecords = 0,
                PageNumber = 0,
                PageSize = 0,
                Code = StatusCodes.Status400BadRequest
            };
        }
    }
}
