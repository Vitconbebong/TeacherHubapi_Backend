#region Usings
using Microsoft.AspNetCore.Mvc;
using TeacherHub.Api.Dtos;
using TeacherHub.Api.Services;
#endregion

namespace TeacherHub.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        #region Fields

        private readonly IAuthService _authService;

        #endregion

        #region Constructor

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        #endregion

        #region API Endpoints

        /// <summary>
        /// Registers a new user (Admin, Teacher, or Student).
        /// </summary>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // A simple validation for Role
            var validRoles = new[] { "Admin", "Teacher", "Student" };
            if (!validRoles.Contains(registerDto.Role, StringComparer.OrdinalIgnoreCase))
            {
                return BadRequest("Invalid Role. Must be 'Admin', 'Teacher', or 'Student'.");
            }

            var (isSuccess, data) = await _authService.RegisterAsync(registerDto);

            if (!isSuccess)
            {
                // If registration failed (e.g., user exists)
                return BadRequest(new { message = data });
            }

            // If registration is successful
            return Ok(new { userId = data });
        }

        /// <summary>
        /// Logs in a user and returns a JWT token.
        /// </summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var (isSuccess, data) = await _authService.LoginAsync(loginDto);

            if (!isSuccess)
            {
                // If login failed (wrong credentials)
                return Unauthorized(new { message = data });
            }

            // If login is successful, return the token
            return Ok(new { token = data });
        }

        #endregion
    }
}