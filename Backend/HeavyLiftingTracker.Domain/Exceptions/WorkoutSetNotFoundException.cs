
namespace HeavyLiftingTracker.Domain.Exceptions
{
    public class WorkoutSetNotFoundException : DomainException
    {
        public WorkoutSetNotFoundException(int id)
            : base($"Workout set with ID {id} was not found.")
        {
        }
    }
}
