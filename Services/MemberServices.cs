using GYM_Project.IRepositories;
using GYM_Project.IServices;
using GYM_Project.ViewModels.Member;

namespace GYM_Project.Services;

public class MemberServices:IMemberServices
{
    private readonly IMemberRepository _memberRepository;

    public MemberServices(IMemberRepository memberRepository)
    {
        _memberRepository = memberRepository;
    }

    public async Task<IEnumerable<MemberViewModel>> GetAllAsync(CancellationToken ct = default)
    {
        var members = await _memberRepository.GetAllAsync(ct);

        var membersViewModel = members.Select(m => new MemberViewModel()
        {
            Id = m.Id,
            Name = m.Name,
            Email = m.Email,
            Gender = m.Gender.ToString(),
            Phone = m.Phone,
            Photo = m.Photo
        });


        return membersViewModel;

    }

    public async Task<MemberDetailsViewModel?> GetMemberDetailsWithPlan(int Id, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var member = await _memberRepository.GetByIdWithCurrentOrUpcompingMembership(Id, now,ct);

        if (member is null)
            return null;

        var memberDetails = new MemberDetailsViewModel()
        {
            Id = member.Id,
            Name = member.Name,
            Email = member.Email,
            DateOfBirth = member.DateOfBirth.ToShortDateString(),
            Gender = member.Gender.ToString(),
            Phone = member.Phone,
            Photo = member.Photo,
            Address = $"{member.Address.BuildingNumber} - {member.Address.Streat} -{member.Address.City}",
            PlanName = member.MemberSubscriptions.FirstOrDefault()?.Plan?.Name,
            MemberShipStartDate = member.MemberSubscriptions.FirstOrDefault()?.StartDate.ToShortDateString(),
            MemberShipEndDate = member.MemberSubscriptions.FirstOrDefault()?.EndDate.ToShortDateString(),
            MemberShipStatus = member.MemberSubscriptions.FirstOrDefault() is null ? null :
            member.MemberSubscriptions.FirstOrDefault()?.Status
        };

        return memberDetails;
    }
}
