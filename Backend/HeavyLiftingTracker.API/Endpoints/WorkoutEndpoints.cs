using HeavyLiftingTracker.API.Filters;
using HeavyLiftingTracker.Application.DTOs;
using HeavyLiftingTracker.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HeavyLiftingTracker.API.Endpoints
{
    // Minimal APIs configuration for workout operations
    public static class WorkoutEndpoints
    {
        public static void MapWorkoutEndpoints(this IEndpointRouteBuilder app)
        {
            // Grouping routes under /api/workouts and enforcing JWT Authentication
            var group = app.MapGroup("/api/workouts").RequireAuthorization();

            group.MapPost("/start", async (StartSessionDto dto, IWorkoutService workoutService, ClaimsPrincipal user) =>
            {
                // Extract the logged-in user's ID from the JWT token
                //var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                // Fix: Look for "nameid" explicitly because .NET 10 does not map claims by default
                var userId = user.FindFirst("nameid")?.Value ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userId == null)
                {
                    return Results.Unauthorized();
                }
                var result = await workoutService.StartSessionAsync(dto, userId);
                return Results.Ok(result);
            })
            .AddEndpointFilter<EndpointValidationFilter<StartSessionDto>>();

            group.MapPost("/add-set", async (AddSetDto dto, IWorkoutService workoutService, ClaimsPrincipal user) =>
            {
                // Fix: Look for "nameid" explicitly
                var userId = user.FindFirst("nameid")?.Value ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userId == null)
                {
                    return Results.Unauthorized();
                }

                var success = await workoutService.AddSetAsync(dto, userId);

                if (!success) return Results.BadRequest("Failed to add set. Invalid session or unauthorized access.");

                return Results.Ok("Set added successfully and volume updated.");
            })
            .AddEndpointFilter<EndpointValidationFilter<AddSetDto>>();

            group.MapGet("/exercises", async (string? muscleGroup, IWorkoutService workoutService) =>
            {
                // Simply pass the optional query parameter to the service
                var exercises = await workoutService.GetExercisesAsync(muscleGroup);

                return Results.Ok(exercises);
            });

            group.MapGet("/history", async (IWorkoutService workoutService, ClaimsPrincipal user) =>
            {
                // Extract the logged-in user's ID safely
                var userId = user.FindFirst("nameid")?.Value ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userId == null)
                {
                    return Results.Unauthorized();
                }

                var history = await workoutService.GetWorkoutHistoryAsync(userId);

                return Results.Ok(history);
            });

            // End a Workout Session
            group.MapPut("/sessions/{id}/end", async (int id, [FromBody] EndSessionDto dto, IWorkoutService workoutService, ClaimsPrincipal user) =>
            {
                var userId = user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (userId == null) 
                    return Results.Unauthorized();

                await workoutService.EndSessionAsync(id, dto, userId);
                return Results.NoContent();
            });

            // Update a specific Set
            group.MapPut("/sets/{id}", async (int id, [FromBody] UpdateSetDto dto, IWorkoutService workoutService, ClaimsPrincipal user) =>
            {
                var userId = user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (userId == null) 
                    return Results.Unauthorized();

                await workoutService.UpdateSetAsync(id, dto, userId);
                return Results.NoContent();
            });

            // Delete a specific Set
            group.MapDelete("/sets/{id}", async (int id, IWorkoutService workoutService, ClaimsPrincipal user) =>
            {
                var userId = user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (userId == null) 
                    return Results.Unauthorized();

                await workoutService.DeleteSetAsync(id, userId);
                return Results.NoContent();
            });

            // Delete an entire Workout Session
            group.MapDelete("/sessions/{id}", async (int id, IWorkoutService workoutService, ClaimsPrincipal user) =>
            {
                var userId = user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (userId == null) 
                    return Results.Unauthorized();

                await workoutService.DeleteSessionAsync(id, userId);
                return Results.NoContent();
            });

            // Get Personal Records (PRs)
            group.MapGet("/prs", async (IWorkoutService workoutService, ClaimsPrincipal user) =>
            {
                // Extract the logged-in user's ID safely
                var userId = user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if(userId == null) 
                    return Results.Unauthorized();

                var prs = await workoutService.GetPersonalRecordsAsync(userId);
                return Results.Ok(prs);

            });

            // Get Volume Statistics for the chart
            group.MapGet("/volume-stats", async (int? days, IWorkoutService workoutService, ClaimsPrincipal user) =>
            {
                var userId = user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (userId == null) return Results.Unauthorized();

                // Default to 30 days if the client doesn't specify
                int queryDays = days ?? 30;

                var stats = await workoutService.GetVolumeStatsAsync(userId, queryDays);
                return Results.Ok(stats);
            });

            // Get Dashboard Metrics (Streak and Recovery)
            group.MapGet("/metrics", async (IWorkoutService workoutService, ClaimsPrincipal user) =>
            {
                var userId = user.FindFirst("nameid")?.Value ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userId == null) return Results.Unauthorized();

                var metrics = await workoutService.GetDashboardMetricsAsync(userId);
                return Results.Ok(metrics);
            });
        }
    }
}
