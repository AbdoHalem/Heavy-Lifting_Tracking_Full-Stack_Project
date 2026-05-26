
namespace HeavyLiftingTracker.Application.DTOs
{
    // DTO for returning exercise data to the client
    public class ExerciseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string MuscleGroup { get; set; } = string.Empty;
        public string EquipmentType { get; set; } = string.Empty;
    }
}
