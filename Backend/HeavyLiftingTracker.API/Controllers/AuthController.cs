using AutoMapper;
using HeavyLiftingTracker.Application.DTOs;
using HeavyLiftingTracker.Application.Interfaces;
using HeavyLiftingTracker.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HeavyLiftingTracker.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ITokenService _tokenService;
        private readonly IMapper _mapper;

        // Injecting Identity managers and our custom Token service
        public AuthController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ITokenService tokenService,
            IMapper mapper)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _mapper = mapper;
        }

        [HttpPost("register")]

        public async Task<ActionResult<AuthResponseDto>> RegisterAsync(RegisterDto dto)
        {
            // Map DTO to Entity
            var user = _mapper.Map<ApplicationUser>(dto);

            // Attempt to create user with the provided password
            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors); // Return Identity validation errors
            }

            // Assign Identity Role based on the SubscriptionPlan
            string roleToAssign = dto.SubscriptionPlan == 2 ? "Coach" : "Trainee";

            var roleResult = await _userManager.AddToRoleAsync(user, roleToAssign);
            if (!roleResult.Succeeded)
            {
                // Good practice: log the error or handle it if roles are missing in DB
                return StatusCode(500, "User created, but role assignment failed. Please ensure roles exist in the DB.");
            }

            // Get the roles for this user to include them in the JWT Claims
            var userRoles = await _userManager.GetRolesAsync(user);

            // Generate Token
            var token = _tokenService.CreateToken(user, userRoles);
            return Ok(new AuthResponseDto(token, "User registered successfully"));
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> LoginAsync(LoginDto dto)
        {
            // Check if user exists
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                return Unauthorized("Invalid email or password");
            }

            // Check password
            var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false);
            if (!result.Succeeded)
            {
                return Unauthorized("Invalid email or password");

            }

            // Fetch roles to include in the Token
            var userRoles = await _userManager.GetRolesAsync(user);

            // Generate Token with roles
            var token = _tokenService.CreateToken(user, userRoles);
            return Ok(new AuthResponseDto(token, "Login successful"));
        }

    }
}
