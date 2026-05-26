
namespace HeavyLiftingTracker.Application.DTOs
{
    // DTO for individual sets within a session history
    public class SetHistoryDto
    {
        public int SetNumber { get; set; }
        public string ExerciseName { get; set; } = string.Empty;
        public decimal Weight { get; set; }
        public int Reps { get; set; }
        public int? RPE { get; set; }
    }

    // DTO for the entire workout session history
    public class WorkoutSessionHistoryDto
    {
        public int Id { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string? Notes { get; set; }
        public decimal TotalVolume { get; set; }
        public List<SetHistoryDto> Sets { get; set; } = new();
    }
}
