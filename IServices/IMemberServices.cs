using GYM_Project.ViewModels.Member;

namespace GYM_Project.IServices;

public interface IMemberServices
{
    public Task<IEnumerable<MemberViewModel>> GetAllAsync(CancellationToken ct = default);
    public Task<MemberDetailsViewModel?> GetMemberDetailsWithPlan(int Id,CancellationToken ct = default);
}
