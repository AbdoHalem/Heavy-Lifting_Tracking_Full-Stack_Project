using AutoMapper;
using HeavyLiftingTracker.Application.DTOs;
using HeavyLiftingTracker.Domain.Entities;

namespace HeavyLiftingTracker.Application.Mapping
{
    // AutoMapper profile for User Account related mapping
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            // Map Entity to DTO for viewing the profile
            CreateMap<ApplicationUser, UserProfileDto>();

            // Map DTO to Entity for updating the profile
            CreateMap<UpdateProfileDto, ApplicationUser>();

            // Map Entity to DTO for the Coach's trainees list
            CreateMap<ApplicationUser, TraineeSummaryDto>();

            // Map Entity to DTO for the Explore Coaches list
            CreateMap<ApplicationUser, CoachSummaryDto>();
        }
    }
}
