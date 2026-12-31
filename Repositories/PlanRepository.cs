using GYM_Project.Contexts;
using GYM_Project.Entites;
using GYM_Project.IRepositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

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


        public async Task<Plan?> GetByIdAsync(int id , CancellationToken cancellationToken)
        {
            return await _dbContext.plans.FindAsync([id],cancellationToken);
        }

        public async Task<int> UpdateAsync(CancellationToken cancellationToken)
        {
            try
            {
             return await _dbContext.SaveChangesAsync();
            }
            catch(DbUpdateException ex)
            {
                return 0;
            }
        }

     


    }
}
