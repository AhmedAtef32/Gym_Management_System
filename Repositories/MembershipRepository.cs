using GYM_Project.Contexts;
using GYM_Project.Entites;
using GYM_Project.IRepositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GYM_Project.Repositories
{
    public class MembershipRepository: IMembershipRepository
    {
        private readonly GymDbContext _dbcontext;
        public MembershipRepository(GymDbContext dbContext)
        {
            _dbcontext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<Membership,bool>> predicate, CancellationToken cancellationToken =default)
        {
           return await _dbcontext.memberships.AnyAsync(predicate,cancellationToken);
        }
    }
}
