using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace AbokiFx_bdc.Infrastructure.Persistence.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly AbokiFxContext _context;
        protected readonly DbSet<T> _dbSet;
        protected readonly ILogger _logger;

        public GenericRepository(AbokiFxContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
            _logger = Log.ForContext(GetType());
        }

        public virtual async Task<T?> GetByIdAsync(string id)
        {
            try
            {
                _logger.Information("Fetching {EntityType} with ID: {Id}", typeof(T).Name, id);
                return await _dbSet.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error occurred while fetching {EntityType} with ID: {Id}", typeof(T).Name, id);
                throw;
            }
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            try
            {
                _logger.Information("Fetching all records for {EntityType}", typeof(T).Name);
                return await _dbSet.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error occurred while fetching all records for {EntityType}", typeof(T).Name);
                throw;
            }
        }

        public virtual async Task AddAsync(T entity)
        {
            try
            {
                _logger.Information("Adding new entity of type {EntityType}", typeof(T).Name);
                await _dbSet.AddAsync(entity);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error occurred while adding {EntityType}", typeof(T).Name);
                throw;
            }
        }

        public virtual void Update(T entity)
        {
            try
            {
                _logger.Information("Updating entity of type {EntityType}", typeof(T).Name);
                _dbSet.Update(entity);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error occurred while updating {EntityType}", typeof(T).Name);
                throw;
            }
        }

        public virtual void Delete(T entity)
        {
            try
            {
                _logger.Information("Deleting entity of type {EntityType}", typeof(T).Name);
                _dbSet.Remove(entity);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error occurred while deleting {EntityType}", typeof(T).Name);
                throw;
            }
        }

        public virtual IQueryable<T> Query()
        {
            try
            {
                return _dbSet.AsQueryable();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error occurred while querying {EntityType}", typeof(T).Name);
                throw;
            }
        }
    }
}
