
namespace HeavyLiftingTracker.Domain.Entities
{
    // Represents a dictionary of available exercises (e.g., Bench Press, Squat)
    public class Exercise
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // e.g., Chest, Legs, Back
        public string MuscleGroup { get; set; } = string.Empty;

        // e.g., Barbell, Dumbbell, Machine
        public string EquipmentType { get; set; } = string.Empty;
    }
}
