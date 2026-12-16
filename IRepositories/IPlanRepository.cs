using GYM_Project.Entites;

namespace GYM_Project.IRepositories
{
    public interface IPlanRepository
    {
        public Task<IEnumerable<Plan>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}
