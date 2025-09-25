using AutoMapper;
using QAPortal_Backend.Shared.DTOs;
using QAPortal_Backend.DataAccessLayer.Entities;

namespace QAPortal_Backend.BusinessLogicLayer.Profiles
{
    public class AnswerProfile : Profile
    {
        public AnswerProfile()
        {
            // Answer to AnswerDTO mapping
            CreateMap<Answer, AnswerDTO>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.User != null ? src.User.Username : "Unknown"));
    
            // AnswerCreateDTO to Answer mapping
            CreateMap<AnswerCreateDTO, Answer>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.Question, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore());
        
        }
    }
}