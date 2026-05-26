using HeavyLiftingTracker.Domain.Entities;

namespace HeavyLiftingTracker.Application.Interfaces
{
    // Interface for generating JWT tokens (Abstraction)
    public interface ITokenService
    {
        string CreateToken(ApplicationUser user, IList<string> roles);
    }
}
