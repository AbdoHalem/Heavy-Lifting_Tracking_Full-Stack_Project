
namespace HeavyLiftingTracker.Domain.Exceptions
{
    // Specific exception for missing workouts
    public class WorkoutNotFoundException : DomainException
    {
        public WorkoutNotFoundException(int id)
            : base($"Workout session with ID {id} was not found.")
        {
        }
    }
}
