
using EduTrack.CodeFirst.API.Constants;
using EduTrack.CodeFirst.API.DTOs.Auth;
using EduTrack.CodeFirst.API.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EduTrack.CodeFirst.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // =====================================
        // 1. REGISTER
        // POST: api/auth/register
        // =====================================

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(
            RegisterDto dto)
        {
            if (dto.DateOfBirth == null ||
                dto.DateOfBirth.Value >=
                    DateOnly.FromDateTime(DateTime.UtcNow))
            {
                return BadRequest(new
                {
                    message = "Enter a valid date of birth."
                });
            }

            var result =
                await _authService.RegisterAsync(dto);

            if (result == null)
            {
                return Conflict(new
                {
                    message = "Email is already registered."
                });
            }

            return StatusCode(201, new
            {
                message = "Registration successful.",
                user = result
            });
        }

        // =====================================
        // 2. LOGIN
        // POST: api/auth/login
        // =====================================

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result =
                await _authService.LoginAsync(dto);

            if (result == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password."
                });
            }

            return Ok(result);
        }

        // =====================================
        // 3. USER PROFILE
        // GET: api/auth/me
        // =====================================

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> GetProfile()
        {
            string? userIdClaim =
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized();
            }

            var result =
                await _authService.GetProfileAsync(userId);

            if (result == null)
            {
                return NotFound(new
                {
                    message = "User not found."
                });
            }

            return Ok(result);
        }

        // =====================================
        // 4. TEACHER AUTHORIZATION TEST
        // =====================================

        [Authorize(Roles = Roles.Teacher)]
        [HttpGet("teacher-check")]
        public IActionResult TeacherCheck()
        {
            return Ok(new
            {
                message = "Teacher access granted."
            });
        }
    }
}
