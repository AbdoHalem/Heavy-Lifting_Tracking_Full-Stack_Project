using AutoMapper;
using HeavyLiftingTracker.Application.DTOs;
using HeavyLiftingTracker.Domain.Entities;

namespace HeavyLiftingTracker.Application.Mapping
{
    public class AuthProfile : Profile
    {
        public AuthProfile()
        {
            // Map from RegisterDto to ApplicationUser
            // We map Email to UserName as Identity requires UserName
            CreateMap<RegisterDto, ApplicationUser>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email));
        }
    }
}
