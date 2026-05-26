
namespace HeavyLiftingTracker.Domain.Exceptions
{
    // Exception thrown when a user tries to modify a workout that doesn't belong to them
    public class UnauthorizedWorkoutAccessException : DomainException
    {
        public UnauthorizedWorkoutAccessException()
            : base("You are not authorized to access or modify this workout record.")
        {
        }
    }
}
