using AutoMapper;
using QAPortal_Backend.Shared.DTOs;
using QAPortal_Backend.DataAccessLayer.Entities;

namespace QAPortal_Backend.BusinessLogicLayer.Profiles
{
    public class ApprovalProfile : Profile
    {
        public ApprovalProfile()
        {
            CreateMap<ApprovalRequest, ApprovalRequestDTO>()
                .ForMember(dest => dest.User, opt => opt.MapFrom(src => src.User)); 
            CreateMap<User, UserDTO>();
        }
    }
}