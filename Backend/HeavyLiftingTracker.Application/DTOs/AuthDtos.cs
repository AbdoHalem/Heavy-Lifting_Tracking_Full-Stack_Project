
namespace HeavyLiftingTracker.Application.DTOs
{
    // Record for incoming registration data
    public record RegisterDto(string Email, string Password, string FullName, bool IsMale, decimal BodyWeight, int SubscriptionPlan);

    // Record for incoming login data
    public record LoginDto(string Email, string Password);

    // Record for outgoing response containing the JWT
    public record AuthResponseDto(string Token, string Message);
}
