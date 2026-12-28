using GYM_Project.Contexts;
using GYM_Project.Entites;
using GYM_Project.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace GYM_Project.Repositories;

public class MemberRepository : IMemberRepository
{
    private readonly GymDbContext _dbContext;
    public MemberRepository(GymDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        => await _dbContext.members.ToListAsync(ct);

    public async Task<Member?> GetByIdWithCurrentOrUpcompingMembership(int id, DateTime now,CancellationToken ct = default)
    {

        var member = await _dbContext.members
            .Include(ms => 
                         ms.MemberSubscriptions
                        .Where(ms => ms.MemberId == id && ms.EndDate > now)
                        .OrderBy(ms => ms.StartDate)
                        .Take(1)
                    )
            .ThenInclude(ms => ms.Plan)
            .FirstOrDefaultAsync(m=> m.Id == id);

        return member;

    }
}
