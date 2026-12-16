using GYM_Project.Contexts;
using GYM_Project.Entites;
using GYM_Project.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace GYM_Project.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        public PlanRepository(GymDbContext _dbContext)
        {
            this._dbContext = _dbContext;
            
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var plans = await _dbContext.plans.AsNoTracking().ToListAsync();
            return plans;
        }
    }
}
