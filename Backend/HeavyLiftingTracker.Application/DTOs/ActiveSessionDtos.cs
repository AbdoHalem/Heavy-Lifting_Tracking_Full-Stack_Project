
namespace HeavyLiftingTracker.Application.DTOs
{
    // DTO for ending a session, allowing the user to add optional final notes
    public record EndSessionDto(string? Notes);

    // DTO for updating an existing set's performance metrics
    public record UpdateSetDto(decimal Weight, int Reps, int? RPE);

}
