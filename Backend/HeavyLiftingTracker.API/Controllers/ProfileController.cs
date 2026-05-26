using AutoMapper;
using HeavyLiftingTracker.Application.DTOs;
using HeavyLiftingTracker.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HeavyLiftingTracker.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Protect all endpoints in this controller; only logged-in users can access
    public class ProfileController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        public ProfileController(UserManager<ApplicationUser> userManager, IMapper mapper)
        {
            _userManager = userManager;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<UserProfileDto>> GetProfileAsync()
        {
            // Extract the user ID from the JWT token
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized();

            // Fetch the user from the database
            var user = await _userManager.FindByIdAsync(userId);
            if(user == null)
                return NotFound("User not found.");

            // Map the entity to the DTO and return
            var profileDto = _mapper.Map<UserProfileDto>(user);
            return Ok(profileDto);
        }

        [HttpPut]
        public async Task<ActionResult<UserProfileDto>> UpdateProfileAsync(UpdateProfileDto dto)
        {
            // Extract the user ID from the JWT token
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized();

            // Fetch the user from the database
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound("User not found.");

            // Update the allowed properties using AutoMapper
            _mapper.Map(dto, user);

            // Save changes to the database using Identity's built-in method
            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            // Return the updated profile
            var updatedProfileDto = _mapper.Map<UserProfileDto>(user);
            return Ok(updatedProfileDto);
        }

        [HttpPost("assign-coach")]
        public async Task<ActionResult> AssignCoachAsync(AssignCoachDto dto)
        {
            // Extract the user ID from the JWT token
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized();

            var user = await _userManager.FindByIdAsync(userId);
            if(user == null)
                return NotFound("User not found.");

            // Security Check: Block free tier users from hiring a coach
            if (user.SubscriptionPlan == 0 && !string.IsNullOrWhiteSpace(dto.CoachId))
            {
                return BadRequest("Hiring a coach requires a Premium subscription.");
            }

            // Check if the trainee wants to leave their current coach (empty/null CoachId)
            if (string.IsNullOrWhiteSpace(dto.CoachId))
            {
                user.CoachId = null; // Clear the coach assignment in the database
            }
            else
            {
                // Fetch and validate the incoming Coach ID
                var coach = await _userManager.FindByIdAsync(dto.CoachId);
                if (coach == null)
                    return NotFound("Coach not found.");

                // Security Check: Ensure the target user actually has the "Coach" role
                var isCoach = await _userManager.IsInRoleAsync(coach, "Coach");
                if (!isCoach)
                    return BadRequest("The selected user is not registered as a Coach.");

                user.CoachId = dto.CoachId; // Assign the new coach
            }

            // Save changes to the database using Identity
            var result = await _userManager.UpdateAsync(user);
            if(!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok("Coach assigned successfully.");
        }

        [HttpGet("explore-coaches")]
        public async Task<ActionResult<IEnumerable<CoachSummaryDto>>> ExploreCoachesAsync()
        {
            // 1. Get current user ID from token
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            // 2. Fetch user to check their plan
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound("User not found.");

            // 3. Security Check: Block free tier users (Plan 0) from seeing coaches
            if (user.SubscriptionPlan == 0)
            {
                return BadRequest("Explore Coaches is a Premium feature. Please upgrade your account.");
            }

            // 4. Fetch all users who are assigned the "Coach" role in the database
            var coaches = await _userManager.GetUsersInRoleAsync("Coach");

            if (coaches == null || !coaches.Any())
            {
                // Return an empty list if no coaches are found, rather than an error
                return Ok(new List<CoachSummaryDto>());
            }

            // 5. Map the heavy ApplicationUser entities to the lightweight CoachSummaryDto
            var coachesDto = _mapper.Map<IEnumerable<CoachSummaryDto>>(coaches);

            // 6. Return the list to the Front-end
            return Ok(coachesDto);
        }

        [HttpPost("upgrade")]
        public async Task<ActionResult> UpgradeToPremiumAsync()
        {
            // 1. Get the current user ID
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            // 2. Find the user in the database
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound("User not found.");

            // 3. Check if they are already Premium (1) or Coach (2)
            if (user.SubscriptionPlan >= 1)
            {
                return BadRequest("You are already on a Premium plan or higher.");
            }

            // 4. Upgrade the user to Premium (Plan 1)
            user.SubscriptionPlan = 1;

            // 5. Save changes
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded) return BadRequest(result.Errors);

            return Ok("Account upgraded to Premium successfully!");
        }

        [HttpPost("downgrade")]
        public async Task<ActionResult> CancelPremiumAsync()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound("User not found.");

            // Security checks
            if (user.SubscriptionPlan == 0) return BadRequest("You are already on the basic plan.");
            if (user.SubscriptionPlan == 2) return BadRequest("Coaches cannot downgrade to basic.");

            // Downgrade to basic and remove coach assignment
            user.SubscriptionPlan = 0;
            user.CoachId = null;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded) return BadRequest(result.Errors);

            return Ok("Subscription cancelled. You are now on the basic plan.");
        }
    }
}
