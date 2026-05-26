
namespace HeavyLiftingTracker.Application.DTOs
{
    // Record for starting a new gym session
    public record StartSessionDto(string? Notes);

    // Record for logging a specific set (e.g., 100kg for 5 reps)
    public record AddSetDto(int WorkoutSessionId, int ExerciseId, int SetNumber, decimal Weight, int Reps, int? RPE);

    // Record to return the session overview to the user
    public record SessionOverviewDto(int Id, DateTime StartTime, decimal TotalVolume, string? Notes);
}
