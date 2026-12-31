using AutoMapper;
using GYM_Project.Entites;
using GYM_Project.ViewModels.Member;

namespace GYM_Project.Profiles;

public class MapperProfile:Profile
{
    public MapperProfile()
    {

        MemberMap();

    }

    private void MemberMap()
    {
        CreateMap<Member, MemberViewModel>()
           .ForMember(dest => dest.Gender, option => option.MapFrom(src => src.Gender.ToString()));


        CreateMap<Member, MemberDetailsViewModel>()
            .ForMember(dest => dest.DateOfBirth, option => option.MapFrom(src => src.DateOfBirth.ToShortDateString()))
            .ForMember(dest => dest.Address, option => option.MapFrom(src => $"{src.Address.BuildingNumber} - ${src.Address.Streat} - {src.Address.City}"))
            .ForMember(dest => dest.PlanName, option => option.MapFrom(src => src.MemberSubscriptions.FirstOrDefault().Plan.Name))
            .ForMember(dest => dest.MemberShipEndDate, option => option.MapFrom(src => src.MemberSubscriptions.FirstOrDefault().EndDate.ToShortDateString()))
            .ForMember(dest => dest.MemberShipStatus, option => option.MapFrom(src => src.MemberSubscriptions.FirstOrDefault() == null ? null :
            src.MemberSubscriptions.FirstOrDefault().Status));


        CreateMap<CreateMemberViewModel, Member>()
        .ForPath(dest => dest.Address.BuildingNumber, opt => opt.MapFrom(src => src.BuildingNumber))
        .ForPath(dest => dest.Address.Streat, opt => opt.MapFrom(src => src.Street))
        .ForPath(dest => dest.Address.City, opt => opt.MapFrom(src => src.City));



        CreateMap<Member, EditMemberViewModel>()
            .ForMember(dest => dest.BuildingNumber,opt => opt.MapFrom(src => src.Address.BuildingNumber))
            .ForMember(dest => dest.Street,opt => opt.MapFrom(src => src.Address.Streat))
            .ForMember(dest => dest.City,opt => opt.MapFrom(src => src.Address.City))
            .ReverseMap()
            .ForPath(dest => dest.Address.BuildingNumber,opt => opt.MapFrom(src => src.BuildingNumber))
            .ForPath(dest => dest.Address.Streat,opt => opt.MapFrom(src => src.Street))
            .ForPath(dest => dest.Address.City,opt => opt.MapFrom(src => src.City));





    }
}
