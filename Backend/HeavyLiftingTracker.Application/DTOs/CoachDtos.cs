
namespace HeavyLiftingTracker.Application.DTOs
{
    // DTO for the trainee to submit the ID of the coach they want to train with
    public class AssignCoachDto
    {
        public string CoachId { get; set; } = string.Empty;
    }

    // DTO to display a summary of the trainee for the coach's dashboard
    public class TraineeSummaryDto
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public decimal BodyWeight { get; set; }
    }

    // DTO to display coach details for trainees in the "Explore Coaches" page
    public class CoachSummaryDto
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public decimal BodyWeight { get; set; }
        // You can add more fields later like ProfilePictureUrl, Bio, or Rating
    }
}
