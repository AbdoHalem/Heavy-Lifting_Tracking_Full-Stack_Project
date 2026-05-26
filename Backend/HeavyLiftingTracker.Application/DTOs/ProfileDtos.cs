
namespace HeavyLiftingTracker.Application.DTOs
{
    // DTO for returning the user's profile information
    public record UserProfileDto(string Email, string FullName,
        bool IsMale, decimal BodyWeight, int SubscriptionPlan, string? CoachId);

    // DTO for updating specific profile fields (e.g., updating weight after a diet)
    public class UpdateProfileDto
    {
        public string FullName { get; set; } = string.Empty;
        public decimal BodyWeight { get; set; }
    }
}
