using HeavyLiftingTracker.Application.DTOs;

namespace HeavyLiftingTracker.Application.Interfaces
{
    // Business logic contract for workouts
    public interface IWorkoutService
    {
        Task<SessionOverviewDto> StartSessionAsync(StartSessionDto dto, string userId);
        Task<bool> AddSetAsync(AddSetDto dto, string currentUserId);
        Task<IEnumerable<ExerciseDto>> GetExercisesAsync(string? muscleGroup = null);
        Task<IEnumerable<WorkoutSessionHistoryDto>> GetWorkoutHistoryAsync(string userId);
        Task EndSessionAsync(int sessionId, EndSessionDto dto, string userId);
        Task UpdateSetAsync(int setId, UpdateSetDto dto, string userId);
        Task DeleteSetAsync(int setId, string userId);
        Task DeleteSessionAsync(int sessionId, string userId);
        Task<IEnumerable<PersonalRecordDto>> GetPersonalRecordsAsync(string userId);
        Task<IEnumerable<VolumeStatDto>> GetVolumeStatsAsync(string userId, int days = 30);
        Task<DashboardMetricsDto> GetDashboardMetricsAsync(string userId);
    }
}
