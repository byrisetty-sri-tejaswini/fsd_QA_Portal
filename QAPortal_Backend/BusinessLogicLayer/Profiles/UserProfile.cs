using AutoMapper;
using Microsoft.Data.SqlClient;
using QAPortal_Backend.Shared.DTOs;
using QAPortal_Backend.DataAccessLayer.Entities;

namespace QAPortal_Backend.BusinessLogicLayer.Profiles
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            // User to UserDTO mapping
            CreateMap<User, UserDTO>().ReverseMap().ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()));

            // UserCreateDTO to User mapping (ignore password field, it'll be handled separately)
            CreateMap<UserCreateDTO, User>()
                .ForMember(dest => dest.Password, opt => opt.Ignore()) 
                // .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));
        }
    }
}