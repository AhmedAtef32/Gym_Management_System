using AutoMapper;
using GYM_Project.Entites;
using GYM_Project.IRepositories;
using GYM_Project.IServices;
using GYM_Project.ViewModels.Member;

namespace GYM_Project.Services;

public class MemberServices:IMemberServices
{
    private readonly IMemberRepository _memberRepository;
    private readonly IMapper _mapper;

    public MemberServices(IMemberRepository memberRepository, IMapper mapper)
    {
        _memberRepository = memberRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<MemberViewModel>> GetAllAsync(CancellationToken ct = default)
    {
        var members = await _memberRepository.GetAllAsync(ct);

        var membersViewModel = _mapper.Map<IEnumerable<MemberViewModel>>(members);


        return membersViewModel;

    }

    public async Task<MemberDetailsViewModel?> GetMemberDetailsWithPlan(int Id, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var member = await _memberRepository.GetByIdWithCurrentOrUpcompingMembership(Id, now,ct);

        if (member is null)
            return null;

        var memberDetails = _mapper.Map<MemberDetailsViewModel>(member);

        return memberDetails;
    }

    public async Task<EditMemberViewModel?> GetMemberForEditAsync(int Id, CancellationToken ct = default)
    {
        var member = await _memberRepository.GetByIdAsync(Id, ct);

        if (member is null)
            return null;

        var EditMemberViewModel = _mapper.Map<EditMemberViewModel>(member);

        return EditMemberViewModel;
    }


    public async Task<bool> CreateAsync(CreateMemberViewModel createMemberViewModel,CancellationToken ct = default)
    {
        if (await _memberRepository.AnyAsync(m => m.Email == createMemberViewModel.Email || m.Phone == createMemberViewModel.Phone, ct))
            return false;


        var member = _mapper.Map<Member>(createMemberViewModel);

        return await _memberRepository.CreateAsync(member) > 0;


    }
}
