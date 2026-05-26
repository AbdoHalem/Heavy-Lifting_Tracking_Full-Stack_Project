
namespace HeavyLiftingTracker.Domain.Entities
{
    // Represents a single set of lifting (e.g., 100kg for 5 reps)
    public class WorkoutSet
    {
        public int Id { get; set; }

        // Link to the specific exercise within the session
        public int WorkoutExerciseId { get; set; }
        public virtual WorkoutExercise WorkoutExercise { get; set; } = null!;

        // 1st set, 2nd set, etc.
        public int SetNumber { get; set; }

        // Weight lifted in kilograms
        public decimal Weight { get; set; }

        // Number of repetitions performed
        public int Reps { get; set; }

        // Rate of Perceived Exertion (1-10) to measure difficulty
        public int? RPE { get; set; }

        // Flag to easily query personal records for the UI highlights
        public bool IsPersonalRecord { get; set; }
    }
}
