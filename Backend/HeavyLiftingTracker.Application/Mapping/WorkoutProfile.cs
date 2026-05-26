using AutoMapper;
using HeavyLiftingTracker.Application.DTOs;
using HeavyLiftingTracker.Domain.Entities;

namespace HeavyLiftingTracker.Application.Mapping
{
    // AutoMapper profile for Workout related mapping
    public class WorkoutProfile : Profile
    {
        public WorkoutProfile()
        {
            // Map DTO to Entity for Session
            CreateMap<StartSessionDto, WorkoutSession>();

            // Map Entity to DTO for Session Overview
            CreateMap<WorkoutSession, SessionOverviewDto>();

            // Map DTO to Entity for Set
            CreateMap<AddSetDto, WorkoutSet>();

            // Map from Entity to DTO for the catalog
            CreateMap<Exercise, ExerciseDto>();

            // Map the Set entity to SetHistoryDto, extracting the Exercise Name
            CreateMap<WorkoutSet, SetHistoryDto>()
                .ForMember(dest => dest.ExerciseName, opt => opt.MapFrom(src => src.WorkoutExercise.Exercise.Name));

            // Map the WorkoutSession entity to WorkoutSessionHistoryDto and flatten the Sets
            CreateMap<WorkoutSession, WorkoutSessionHistoryDto>()
                .ForMember(dest => dest.Sets, opt => opt.MapFrom(src => src.WorkoutExercises.SelectMany(we => we.Sets)));

            // Map the update DTO to the WorkoutSet entity
            CreateMap<UpdateSetDto, WorkoutSet>();

            // Map Database Aggregation Models to DTOs for the Dashboard
            CreateMap<PersonalRecordModel, PersonalRecordDto>();
            CreateMap<VolumeStatModel, VolumeStatDto>();

        }
    }
}
