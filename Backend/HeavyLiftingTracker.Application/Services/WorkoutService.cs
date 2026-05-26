using AutoMapper;
using HeavyLiftingTracker.Application.DTOs;
using HeavyLiftingTracker.Application.Interfaces;
using HeavyLiftingTracker.Domain.Entities;
using HeavyLiftingTracker.Domain.Exceptions;
using HeavyLiftingTracker.Domain.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace HeavyLiftingTracker.Application.Services
{
    // Implementation of the core workout business logic
    public class WorkoutService : IWorkoutService
    {
        private readonly IWorkoutRepository _repository;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;

        public WorkoutService(IWorkoutRepository repository, IMapper mapper, IMemoryCache cache)
        {
            _repository = repository;
            _mapper = mapper;
            _cache = cache;
        }

        public async Task<SessionOverviewDto> StartSessionAsync(StartSessionDto dto, string userId)
        {
            // Create a new workout session entity based on the provided DTO and user ID
            var session = _mapper.Map<WorkoutSession>(dto);
            session.UserId = userId;
            session.StartTime = DateTime.UtcNow;
            session.TotalVolume = 0;

            // Add the new session to the database
            await _repository.CreateSessionAsync(session);
            await _repository.SaveChangesAsync();

            var resultDto = _mapper.Map<SessionOverviewDto>(session);

            // Cache the session overview for 2 hours (typical workout duration)
            var cacheKey = $"Session_{session.Id}";
            _cache.Set(cacheKey, session, TimeSpan.FromHours(2));

            return resultDto;
        }

        public async Task<bool> AddSetAsync(AddSetDto dto, string currentUserId)
        {
            // 1. Fetch fresh from DB (Tracked by EF Core)
            var session = await _repository.GetSessionByIdAsync(dto.WorkoutSessionId);

            // Security check
            if (session == null || session.UserId != currentUserId)
            {
                return false;
            }

            // 2. Check if the exercise is already registered in this session
            var workoutExercise = session.WorkoutExercises.FirstOrDefault(we => we.ExerciseId == dto.ExerciseId);
            if (workoutExercise == null)
            {
                workoutExercise = new WorkoutExercise
                {
                    // Do NOT set Id, let SQL Server handle it
                    ExerciseId = dto.ExerciseId,
                    SortOrder = session.WorkoutExercises.Count + 1,
                    Sets = new List<WorkoutSet>() // Initialize the collection for the new exercise
                };
                session.WorkoutExercises.Add(workoutExercise);
            }

            // Ensure Sets collection is ready (in case it's a new exercise or EF left it null)
            workoutExercise.Sets ??= new List<WorkoutSet>();

            // 3. Manually construct the new set to absolutely guarantee no ID is mapped by mistake
            var newSet = new WorkoutSet
            {
                SetNumber = dto.SetNumber,
                Weight = dto.Weight,
                Reps = dto.Reps,
                RPE = dto.RPE,
                IsPersonalRecord = false
            };

            // 4. THE MAGIC: Just add to the tracked collection. 
            // Do NOT call _repository.AddSetAsync() to prevent EF Core state confusion!
            workoutExercise.Sets.Add(newSet);

            // Update total volume
            session.TotalVolume += (dto.Weight * dto.Reps);

            // 5. Save changes - EF Core automatically figures out that only the newSet (and maybe new workoutExercise) needs to be INSERTED
            await _repository.SaveChangesAsync();

            // 6. Invalidate caches so the frontend gets fresh data
            _cache.Remove($"Session_{dto.WorkoutSessionId}");
            _cache.Remove($"WorkoutHistory_{currentUserId}");
            _cache.Remove($"Analytics_Volume_{currentUserId}");
            _cache.Remove($"Analytics_PRs_{currentUserId}");
            _cache.Remove($"Analytics_Metrics_{currentUserId}");
            return true;
        }

        // Retrieves exercises using AutoMapper and In-Memory Caching to reduce DB load
        public async Task<IEnumerable<ExerciseDto>> GetExercisesAsync(string? muscleGroup = null)
        {
            // Create a dynamic cache key based on the requested filter
            string cacheKey = string.IsNullOrWhiteSpace(muscleGroup)
                ? "AllExercises"
                : $"Exercises_{muscleGroup.ToLower()}";

            // Try to get data from cache first
            if (!_cache.TryGetValue(cacheKey, out IEnumerable<ExerciseDto>? exercisesDto))
            {
                // If not found in cache, fetch from database
                var exercises = await _repository.GetExercisesAsync(muscleGroup);

                // Use AutoMapper to map the entities to DTOs
                exercisesDto = _mapper.Map<IEnumerable<ExerciseDto>>(exercises);

                // Cache the results for 24 hours since exercise lists rarely change
                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromHours(24));

                _cache.Set(cacheKey, exercisesDto, cacheOptions);
            }

            return exercisesDto!;
        }

        // Retrieves user's workout history using AutoMapper and short-lived caching
        public async Task<IEnumerable<WorkoutSessionHistoryDto>> GetWorkoutHistoryAsync(string userId)
        {
            // Create a unique cache key for each user
            string cacheKey = $"WorkoutHistory_{userId}";

            // Try to get data from cache
            if (!_cache.TryGetValue(cacheKey, out IEnumerable<WorkoutSessionHistoryDto>? historyDto))
            {
                // Fetch from DB if cache is empty or expired
                var historyEntities = await _repository.GetWorkoutHistoryAsync(userId);

                // Map Entities to DTOs
                historyDto = _mapper.Map<IEnumerable<WorkoutSessionHistoryDto>>(historyEntities);

                // Cache for only 2 minutes (Short TTL) to prevent stale data while reducing DB spamming
                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(2));

                _cache.Set(cacheKey, historyDto, cacheOptions);
            }

            return historyDto!;
        }

        // Completes an active session by setting the end time and updating notes
        public async Task EndSessionAsync(int sessionId, EndSessionDto dto, string userId)
        {
            var session = await _repository.GetSessionByIdAsync(sessionId)
                ?? throw new WorkoutNotFoundException(sessionId);

            // Security check: Ensure the user owns this session
            if (session.UserId != userId)
                throw new UnauthorizedAccessException();

            session.EndTime = DateTime.UtcNow;
            if (!string.IsNullOrWhiteSpace(dto.Notes))
            {
                session.Notes = dto.Notes;
            }

            await _repository.SaveChangesAsync();

            // Invalidate the cache so the history endpoint fetches the updated data
            _cache.Remove($"WorkoutHistory_{userId}");
            _cache.Remove($"Analytics_Volume_{userId}");
            _cache.Remove($"Analytics_PRs_{userId}");
            _cache.Remove($"Analytics_Metrics_{userId}");
        }

        // Updates the weight, reps, or RPE of an existing set
        public async Task UpdateSetAsync(int setId, UpdateSetDto dto, string userId)
        {
            var set = await _repository.GetSetByIdAsync(setId)
                ?? throw new WorkoutSetNotFoundException(setId);

            // Security check: Traverse up to the session to verify ownership
            if(set.WorkoutExercise.WorkoutSession.UserId != userId)
                throw new UnauthorizedWorkoutAccessException();

            // Map the new values onto the existing tracked entity
            _mapper.Map(dto, set);
            // Save changes to the database
            await _repository.SaveChangesAsync();

            // Invalidate the cache for the session to ensure updated data is shown in history
            _cache.Remove($"WorkoutHistory_{userId}");
            _cache.Remove($"Analytics_Volume_{userId}");    
            _cache.Remove($"Analytics_PRs_{userId}");
        }

        // Permanently deletes a set from the workout
        public async Task DeleteSetAsync(int setId, string userId)
        {
            var set = await _repository.GetSetByIdAsync(setId)
                ?? throw new WorkoutSetNotFoundException(setId);

            if(set.WorkoutExercise.WorkoutSession.UserId != userId)
                throw new UnauthorizedWorkoutAccessException();

            _repository.RemoveSet(set);
            await _repository.SaveChangesAsync();

            // Invalidate the cache
            _cache.Remove($"WorkoutHistory_{userId}");
            _cache.Remove($"Analytics_Volume_{userId}");
            _cache.Remove($"Analytics_PRs_{userId}");
        }

        // Permanently deletes a workout session and all its related exercises and sets
        public async Task DeleteSessionAsync(int sessionId, string userId)
        {
            var session = await _repository.GetSessionByIdAsync(sessionId)
                ?? throw new WorkoutNotFoundException(sessionId);

            if (session.UserId != userId)
                throw new UnauthorizedWorkoutAccessException();

            // Safe deletion: Remove all related sets and exercises first to maintain referential integrity
            _repository.RemoveSession(session);
            await _repository.SaveChangesAsync();

            // Invalidate the cache
            _cache.Remove($"WorkoutHistory_{userId}");
            _cache.Remove($"Analytics_Volume_{userId}");
            _cache.Remove($"Analytics_PRs_{userId}");
        }

        // Retrieves user's Personal Records using AutoMapper and In-Memory Caching
        public async Task<IEnumerable<PersonalRecordDto>> GetPersonalRecordsAsync(string userId)
        {
            string cacheKey = $"Analytics_PRs_{userId}";

            if(!_cache.TryGetValue(cacheKey, out IEnumerable<PersonalRecordDto>? prsDto))
            {
                var prsModels = await _repository.GetPersonalRecordsAsync(userId);

                // Use AutoMapper to map Models to DTOs
                prsDto = _mapper.Map<IEnumerable<PersonalRecordDto>>(prsModels);

                // Cache the PRs for 1 hour since they don't change frequently
                _cache.Set(cacheKey, prsDto, TimeSpan.FromHours(1));
            }
            // Return the cached or freshly retrieved PRs
            return prsDto!;
        }

        // Retrieves user's Volume Stats using AutoMapper and In-Memory Caching
        public async Task<IEnumerable<VolumeStatDto>> GetVolumeStatsAsync(string userId, int days = 30)
        {
            string cacheKey = $"Analytics_Volume_{userId}_{days}";

            if (!_cache.TryGetValue(cacheKey, out IEnumerable<VolumeStatDto>? volumeDto))
            {
                var volumeModels = await _repository.GetVolumeStatsAsync(userId, days);

                volumeDto = _mapper.Map<IEnumerable<VolumeStatDto>>(volumeModels);

                _cache.Set(cacheKey, volumeDto, TimeSpan.FromHours(1));
            }
            // Return the cached or freshly retrieved volume stats
            return volumeDto!;
        }

        // Calculates user streaks and muscle recovery status
        public async Task<DashboardMetricsDto> GetDashboardMetricsAsync(string userId)
        {
            string cacheKey = $"Analytics_Metrics_{userId}";

            if (!_cache.TryGetValue(cacheKey, out DashboardMetricsDto? metrics))
            {
                metrics = new DashboardMetricsDto { RecoveryPercentage = 100, Status = "Fresh", CurrentStreak = 0 };

                // 1. Calculate Streak
                var workoutDates = (await _repository.GetWorkoutDatesAsync(userId)).ToList();
                DateTime today = DateTime.UtcNow.Date; // Use UTC to avoid timezone issues

                if (workoutDates.Any())
                {
                    // If the user worked out today or yesterday, the streak is alive
                    if (workoutDates[0] == today || workoutDates[0] == today.AddDays(-1))
                    {
                        metrics.CurrentStreak = 1;
                        for (int i = 0; i < workoutDates.Count - 1; i++)
                        {
                            if ((workoutDates[i] - workoutDates[i + 1]).TotalDays == 1)
                            {
                                metrics.CurrentStreak++;
                            }
                            else
                            {
                                break; // Streak broken
                            }
                        }
                    }
                }

                // 2. Calculate Recovery
                var lastSession = await _repository.GetLatestCompletedSessionAsync(userId);
                if (lastSession != null && lastSession.EndTime.HasValue)
                {
                    var hoursSinceWorkout = (DateTime.UtcNow - lastSession.EndTime.Value).TotalHours;

                    if (hoursSinceWorkout < 48)
                    {
                        // 50% base drop + recovery rate of ~1.04% per hour over 48 hours
                        metrics.RecoveryPercentage = 50 + (int)(hoursSinceWorkout * 1.04);
                        if (metrics.RecoveryPercentage > 100) metrics.RecoveryPercentage = 100;

                        metrics.Status = metrics.RecoveryPercentage < 75 ? "Fatigued" : "Recovering";
                    }
                    else
                    {
                        metrics.RecoveryPercentage = 100;
                        metrics.Status = "Fully Recovered";
                    }
                }

                // Cache the metrics for 1 hour
                _cache.Set(cacheKey, metrics, TimeSpan.FromHours(1));
            }

            return metrics!;
        }
    }
}
