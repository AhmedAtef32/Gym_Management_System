using GYM_Project.Entites;
using System.Linq.Expressions;

namespace GYM_Project.IRepositories
{
    public interface IPlanRepository
    {
        public Task<IEnumerable<Plan>> GetAllAsync(CancellationToken cancellationToken = default);

        public Task<Plan?> GetByIdAsync(int id, CancellationToken cancellationToken);
        public Task<int> UpdateAsync( CancellationToken cancellationToken);


    }
}
