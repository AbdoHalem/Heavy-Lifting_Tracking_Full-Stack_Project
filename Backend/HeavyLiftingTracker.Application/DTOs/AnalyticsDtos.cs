
namespace HeavyLiftingTracker.Application.DTOs
{
    // DTO to send Personal Record data to the frontend Dashboard
    public class PersonalRecordDto
    {
        public string ExerciseName { get; set; } = string.Empty;
        public decimal MaxWeight { get; set; }
    }

    // DTO to send Volume Stats for charting in the frontend
    public class VolumeStatDto
    {
        public DateTime Date { get; set; }
        public decimal TotalVolume { get; set; }
    }

    // DTO to send Dashboard Metrics (Streak & Recovery) to the frontend
    public class DashboardMetricsDto
    {
        public int CurrentStreak { get; set; }
        public int RecoveryPercentage { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
