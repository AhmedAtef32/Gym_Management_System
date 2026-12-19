using GYM_Project.Entites;
using System.Linq.Expressions;

namespace GYM_Project.IRepositories
{
    public interface IMembershipRepository
    {
        public Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken cancellationToken = default);
    }
}
