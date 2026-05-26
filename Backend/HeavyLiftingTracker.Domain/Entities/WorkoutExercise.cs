
namespace HeavyLiftingTracker.Domain.Entities
{
    // The junction table between WorkoutSession and Exercise
    public class WorkoutExercise
    {
        public int Id { get; set; }

        // Link to the specific session
        public int WorkoutSessionId { get; set; }
        public virtual WorkoutSession WorkoutSession { get; set; } = null!;

        // Link to the exercise details
        public int ExerciseId { get; set; }
        public virtual Exercise Exercise { get; set; } = null!;

        // Maintains the order of exercises in the UI (e.g., Squat first, then Leg Press)
        public int SortOrder { get; set; }

        // Navigation property for the sets performed for this exercise
        public virtual ICollection<WorkoutSet> Sets { get; set; } = new List<WorkoutSet>();
    }
}
