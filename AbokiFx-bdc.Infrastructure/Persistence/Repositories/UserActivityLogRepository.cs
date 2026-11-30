using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Infrastructure.Persistence.DataContext;
using Serilog;

namespace AbokiFx_bdc.Infrastructure.Persistence.Repositories
{
    public class UserActivityLogRepository : GenericRepository<UserActivityLog>, IUserActivityLogRepository
    {
        public UserActivityLogRepository(AbokiFxContext context) : base(context) { }
    }
}
