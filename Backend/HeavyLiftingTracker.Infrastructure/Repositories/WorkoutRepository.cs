using HeavyLiftingTracker.Domain.Entities;
using HeavyLiftingTracker.Domain.Interfaces;
using HeavyLiftingTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HeavyLiftingTracker.Infrastructure.Repositories
{
    // Concrete implementation using Entity Framework Core
    public class WorkoutRepository : IWorkoutRepository
    {
        private readonly ApplicationDbContext _context;

        public WorkoutRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<WorkoutSession> CreateSessionAsync(WorkoutSession session)
        {
            await _context.WorkoutSession.AddAsync(session);
            return session;
        }

        public async Task<WorkoutSet> AddSetAsync(WorkoutSet set)
        {
            await _context.WorkoutSet.AddAsync(set);
            return set;
        }

        public async Task<WorkoutSession?> GetSessionByIdAsync(int sessionId)
        {
            // Eager loading to get the full hierarchy of the session
            
            return await _context.WorkoutSession
                .Include(s => s.WorkoutExercises)
                    .ThenInclude(we => we.Exercise)
                .Include(s => s.WorkoutExercises)
                    .ThenInclude(we => we.Sets)
                .AsSplitQuery()     // Prevent Cartesian explosion when including multiple collections
                .FirstOrDefaultAsync(s => s.Id == sessionId);
        }

        // Fetches exercises from the database, optionally filtered by muscle group
        public async Task<IEnumerable<Exercise>> GetExercisesAsync(string? muscleGroup = null)
        {
            var query = _context.Exercise.AsQueryable();

            if (!string.IsNullOrWhiteSpace(muscleGroup))
            {
                query = query.Where(e => e.MuscleGroup.ToLower() == muscleGroup.ToLower());
            }

            return await query.ToListAsync();
        }

        // Fetches the user's workout history by traversing the correct entity hierarchy
        public async Task<IEnumerable<WorkoutSession>> GetWorkoutHistoryAsync(string userId)
        {
            return await _context.WorkoutSession
                .Include(ws => ws.WorkoutExercises)
                    .ThenInclude(we => we.Exercise) // Get the exercise details for the name
                .Include(ws => ws.WorkoutExercises)
                    .ThenInclude(we => we.Sets)     // Get the sets associated with each exercise
                .Where(ws => ws.UserId == userId)
                .OrderByDescending(ws => ws.StartTime)
                .AsSplitQuery() // Prevent Cartesian explosion when including multiple collections
                .ToListAsync();
        }

        // Fetches a specific set and includes the parent hierarchy to verify ownership
        public async Task<WorkoutSet?> GetSetByIdAsync(int setId)
        {
            return await _context.WorkoutSet
            .Include(s => s.WorkoutExercise)
                .ThenInclude(we => we.WorkoutSession)
            .FirstOrDefaultAsync(s => s.Id == setId);
        }

        // Removes a set from the database context
        public void RemoveSet(WorkoutSet set)
        {
            _context.WorkoutSet.Remove(set);
        }

        // Removes an entire session from the database context (Cascades down to sets automatically if configured)
        public void RemoveSession(WorkoutSession session)
        {
            _context.WorkoutSession.Remove(session);
        }

        // Calculates the highest weight lifted per exercise for a specific user
        public async Task<IEnumerable<PersonalRecordModel>> GetPersonalRecordsAsync(string userId)
        {
            return await _context.WorkoutSet
                .Where(ws => ws.WorkoutExercise.WorkoutSession.UserId == userId)
                .GroupBy(ws => ws.WorkoutExercise.Exercise.Name)
                .Select(group => new PersonalRecordModel
                {
                    ExerciseName = group.Key,
                    MaxWeight = group.Max(ws => ws.Weight)  // SQL MAX() function
                })
                .OrderByDescending(pr => pr.MaxWeight)
                .ToListAsync();
        }

        // Groups completed workout sessions by date and calculates total volume for the past X days
        public async Task<IEnumerable<VolumeStatModel>> GetVolumeStatsAsync(string userId, int days = 30)
        {
            var startDate = DateTime.UtcNow.AddDays(-days);

            return await _context.WorkoutSession
                .Where(ws => ws.UserId == userId && ws.StartTime >= startDate && ws.EndTime != null)
                .GroupBy(ws => ws.StartTime.Date)   // Group by the day
                .Select(group => new VolumeStatModel
                {
                    Date = group.Key,
                    TotalVolume = group.Sum(ws => ws.TotalVolume)    // SQL SUM() function
                })
                .OrderBy(v => v.Date)   // Order chronologically for the chart
                .ToListAsync();
        }

        // Fetches only the distinct dates of workouts for streak calculation
        public async Task<IEnumerable<DateTime>> GetWorkoutDatesAsync(string userId)
        {
            return await _context.WorkoutSession
                .Where(ws => ws.UserId == userId)
                .Select(ws => ws.StartTime.Date)
                .Distinct()
                .OrderByDescending(d => d)
                .ToListAsync();
        }

        // Fetches the most recently completed session for recovery calculation
        public async Task<WorkoutSession?> GetLatestCompletedSessionAsync(string userId)
        {
            return await _context.WorkoutSession
                .Where(s => s.UserId == userId && s.EndTime != null)
                .OrderByDescending(s => s.EndTime)
                .FirstOrDefaultAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
