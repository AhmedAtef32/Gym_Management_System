using GYM_Project.Entites;

namespace GYM_Project.IRepositories;

public interface IMemberRepository
{
    public Task<IEnumerable<Member>> GetAllAsync(CancellationToken  ct = default);
    public Task<Member?> GetByIdWithCurrentOrUpcompingMembership(int id , DateTime now, CancellationToken  ct = default);

}
