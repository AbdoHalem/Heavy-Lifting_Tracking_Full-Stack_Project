
namespace HeavyLiftingTracker.Domain.Entities
{
    // Represents a single visit to the gym
    public class WorkoutSession
    {
        public int Id { get; set; }

        // Foreign key to the User
        public string UserId { get; set; } = string.Empty;
        public virtual ApplicationUser User { get; set; } = null!;

        public DateTime StartTime { get; set; } = DateTime.UtcNow;
        public DateTime? EndTime { get; set; }

        // Optional notes about how the user felt during the workout
        public string? Notes { get; set; }

        // Calculated automatically to speed up dashboard queries (Sets * Reps * Weight)
        public decimal TotalVolume { get; set; }

        // Navigation property for the exercises done in this specific session
        public virtual ICollection<WorkoutExercise> WorkoutExercises { get; set; } = new List<WorkoutExercise>();
    }
}
