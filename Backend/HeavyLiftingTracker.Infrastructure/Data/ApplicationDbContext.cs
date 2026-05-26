using HeavyLiftingTracker.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HeavyLiftingTracker.Infrastructure.Data
{
    // Inheriting from IdentityDbContext to automatically generate security tables (Users, Roles, etc.)
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {            
        }

        // DbSets represent the tables in our SQL Server database
        public DbSet<Exercise> Exercise { get; set; }
        public DbSet<WorkoutSession> WorkoutSession { get; set; }
        public DbSet<WorkoutExercise> WorkoutExercise { get; set; }
        public DbSet<WorkoutSet> WorkoutSet { get; set; }

        // Fluent API configurations for entity relationships and constraints
        protected override void OnModelCreating(ModelBuilder builder)
        {
            // IMPORTANT: Must call the base method first for Identity tables to be configured correctly
            base.OnModelCreating(builder);

            // 1. Configure precision for decimal columns (Essential for accurate weight tracking)
            builder.Entity<ApplicationUser>()
                .Property(u => u.BodyWeight)
                .HasColumnType("decimal(5,2)");

            builder.Entity<WorkoutSet>()
                .Property(s => s.Weight)
                .HasColumnType("decimal(5,2)");

            builder.Entity<WorkoutSession>()
                .Property(s => s.TotalVolume)
                .HasColumnType("decimal(8,2)");

            // 2. Configure the self-referencing relationship for Coach and Trainee
            builder.Entity<ApplicationUser>()
                .HasOne(u => u.Coach)
                .WithMany()
                .HasForeignKey(u => u.CoachId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent deleting a coach if they have active trainees

            // 3. Configure relationships and prevent multiple cascade paths (SQL Server limitation)

            // If a user is deleted, delete all their workout sessions
            builder.Entity<WorkoutSession>()
                .HasOne(ws => ws.User)
                .WithMany(u => u.WorkoutSessions)
                .HasForeignKey(ws => ws.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // If a session is deleted, delete its exercise links
            builder.Entity<WorkoutExercise>()
                .HasOne(we => we.WorkoutSession)
                .WithMany(ws => ws.WorkoutExercises)
                .HasForeignKey(we => we.WorkoutSessionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Do NOT delete the dictionary exercise if a workout link is deleted
            builder.Entity<WorkoutExercise>()
                .HasOne(we => we.Exercise)
                .WithMany()
                .HasForeignKey(we => we.ExerciseId)
                .OnDelete(DeleteBehavior.Restrict);

            // If an exercise link is deleted, delete all its sets
            builder.Entity<WorkoutSet>()
                .HasOne(ws => ws.WorkoutExercise)
                .WithMany(we => we.Sets)
                .HasForeignKey(ws => ws.WorkoutExerciseId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
