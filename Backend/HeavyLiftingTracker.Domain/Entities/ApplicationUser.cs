using Microsoft.AspNetCore.Identity;

namespace HeavyLiftingTracker.Domain.Entities
{
    // Represents a user in the system (Trainee or Coach)
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;

        // True for Male, False for Female (Needed for specific strength formulas)
        public bool IsMale { get; set; }

        // Body weight in kilograms
        public decimal BodyWeight { get; set; }

        // 0: Free, 1: Premium, 2: Coach
        public int SubscriptionPlan { get; set; }

        // Self-referencing foreign key for Trainee-Coach relationship
        public string? CoachId { get; set; }
        public virtual ApplicationUser? Coach { get; set; }

        // Navigation property for all workouts done by this user
        public virtual ICollection<WorkoutSession> WorkoutSessions { get; set; } = new List<WorkoutSession>();
    }
}
