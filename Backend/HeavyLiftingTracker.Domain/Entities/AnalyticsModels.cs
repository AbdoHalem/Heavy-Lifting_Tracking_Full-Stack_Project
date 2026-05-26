
namespace HeavyLiftingTracker.Domain.Entities
{
    // Model to hold the result of the database grouping for Personal Records
    public class PersonalRecordModel
    {
        public string ExerciseName { get; set; } = string.Empty;
        public decimal MaxWeight { get; set; }
    }

    // Model to hold the daily total volume statistics
    public class VolumeStatModel
    {
        public DateTime Date { get; set; }
        public decimal TotalVolume { get; set; }
    }
}
