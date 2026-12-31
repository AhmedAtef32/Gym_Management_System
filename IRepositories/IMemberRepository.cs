using GYM_Project.Entites;
using System.Linq.Expressions;

namespace GYM_Project.IRepositories;

public interface IMemberRepository
{
    public Task<IEnumerable<Member>> GetAllAsync(CancellationToken  ct = default);
    public Task<Member?> GetByIdWithCurrentOrUpcompingMembership(int id , DateTime now, CancellationToken  ct = default);
    public Task<Member?> GetByIdAsync(int id ,  CancellationToken  ct = default);
    public Task<int> CreateAsync(Member member, CancellationToken ct = default);

    public Task<bool> AnyAsync(Expression<Func<Member, bool>> Predcate, CancellationToken ct);

}
