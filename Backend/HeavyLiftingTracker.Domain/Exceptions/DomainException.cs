
namespace HeavyLiftingTracker.Domain.Exceptions
{
    // Base exception for all business rules violations in the domain
    public abstract class DomainException : Exception
    {
        protected DomainException(string message) : base(message)
        {
        }
    }
}
