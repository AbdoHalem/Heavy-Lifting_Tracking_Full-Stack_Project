using AutoMapper;
using HeavyLiftingTracker.Application.DTOs;
using HeavyLiftingTracker.Application.Interfaces;
using HeavyLiftingTracker.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HeavyLiftingTracker.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Coach")] // CRITICAL: Only users with the 'Coach' role can access this controller
    public class CoachController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWorkoutService _workoutService;
        private readonly IMapper _mapper;

        // Constructor with dependency injection for UserManager, WorkoutService, and AutoMapper
        public CoachController(UserManager<ApplicationUser> userManager,
            IWorkoutService workoutService, IMapper mapper)
        {
            _userManager = userManager;
            _workoutService = workoutService;
            _mapper = mapper;
        }

        [HttpGet("trainees")]
        public async Task<ActionResult<IEnumerable<TraineeSummaryDto>>> GetMyTraineesAsync()
        {
            var coachId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (coachId == null) 
                return Unauthorized();

            // Fetch all users whose CoachId matches this logged-in coach
            var trainees = await _userManager.Users
                .Where(u => u.CoachId == coachId)
                .ToListAsync();
            // Map the list of ApplicationUser entities to a list of TraineeSummaryDto objects
            var traineesDto = _mapper.Map<IEnumerable<TraineeSummaryDto>>(trainees);
            // Return the list of trainees as an HTTP 200 OK response
            return Ok(traineesDto);
        }

        [HttpGet("trainees/{traineeId}/history")]
        public async Task<ActionResult> GetTraineeHistoryAsync(string traineeId)
        {
            var coachId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (coachId == null) 
                return Unauthorized();

            // 1. Fetch the requested trainee
            var trainee = await _userManager.FindByIdAsync(traineeId);
            if (trainee == null) 
                return NotFound("Trainee not found.");

            // 2. Security Check: Ensure this coach is actually assigned to this trainee
            // We prevent coaches from spying on trainees they don't train
            if (trainee.CoachId != coachId)
                return StatusCode(403, "You are not authorized to view the history of this trainee.");

            // 3. Reuse the existing WorkoutService to get the trainee's history
            var history = await _workoutService.GetWorkoutHistoryAsync(traineeId);
            // Return the workout history as an HTTP 200 OK response
            return Ok(history);
        }
    }
}
