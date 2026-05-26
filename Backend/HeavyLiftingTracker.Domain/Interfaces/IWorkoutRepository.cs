using HeavyLiftingTracker.Domain.Entities;

namespace HeavyLiftingTracker.Domain.Interfaces
{
    // Contract for database operations related to workouts
    public interface IWorkoutRepository
    {
        Task<WorkoutSession> CreateSessionAsync(WorkoutSession session);
        Task<WorkoutSet> AddSetAsync(WorkoutSet set);
        Task<WorkoutSession?> GetSessionByIdAsync(int sessionId);
        Task<IEnumerable<Exercise>> GetExercisesAsync(string? muscleGroup = null);
        Task<IEnumerable<WorkoutSession>> GetWorkoutHistoryAsync(string userId);
        Task<WorkoutSet?> GetSetByIdAsync(int setId);
        void RemoveSet(WorkoutSet set);
        void RemoveSession(WorkoutSession session);
        Task<IEnumerable<PersonalRecordModel>> GetPersonalRecordsAsync(string userId);
        Task<IEnumerable<VolumeStatModel>> GetVolumeStatsAsync(string userId, int days = 30);
        Task<IEnumerable<DateTime>> GetWorkoutDatesAsync(string userId);
        Task<WorkoutSession?> GetLatestCompletedSessionAsync(string userId);
        Task SaveChangesAsync();
    }
}
