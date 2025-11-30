#region Usings
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeacherHub.Api.Dtos;
using TeacherHub.Api.Services;
#endregion

namespace TeacherHub.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin, Teacher")]
    public class TeachersController : ControllerBase
    {
        #region Fields

        private readonly IUserService _userService;

        #endregion

        #region Constructor

        public TeachersController(IUserService userService)
        {
            _userService = userService;
        }

        #endregion

        #region Public API Endpoints (Admin Only)

        /// <summary>
        /// Gets a list of all teacher accounts and profiles.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllTeachers()
        {
            var teachers = await _userService.GetTeachersAsync();
            return Ok(teachers);
        }

        /// <summary>
        /// Gets a single teacher profile by its profile ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTeacherById(string id)
        {
            var teacher = await _userService.GetTeacherByIdAsync(id);
            if (teacher == null)
            {
                return NotFound();
            }
            return Ok(teacher);
        }

        /// <summary>
        /// Creates a new teacher account and profile.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateTeacher([FromBody] CreateTeacherDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var (isSuccess, data) = await _userService.CreateTeacherAsync(dto);

            if (!isSuccess)
            {
                return BadRequest(new { message = data }); // e.g., "Username exists"
            }

            // 'data' is the new TeacherDto
            return CreatedAtAction(nameof(GetTeacherById), new { id = ((TeacherDto)data).Id }, data);
        }

        /// <summary>
        /// Updates an existing teacher's profile.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTeacher(string id, [FromBody] UpdateTeacherDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var (isSuccess, message) = await _userService.UpdateTeacherAsync(id, dto);

            if (!isSuccess)
            {
                return NotFound(new { message }); // e.g., "Teacher profile not found"
            }

            return NoContent(); // 204 No Content
        }

        /// <summary>
        /// Deletes a teacher's account and profile.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTeacher(string id)
        {
            var (isSuccess, message) = await _userService.DeleteTeacherAsync(id);

            if (!isSuccess)
            {
                return NotFound(new { message }); // e.g., "Teacher profile not found"
            }

            return NoContent(); // 204 No Content
        }

        #endregion

        #region Personal Endpoints (Cho Giáo viên tự quản lý)

        /// <summary>
        /// Lấy thông tin hồ sơ của chính giáo viên đang đăng nhập.
        /// </summary>
        [HttpGet("my-profile")]
        [Authorize(Roles = "Teacher, Admin, Student")]
        public async Task<IActionResult> GetMyProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var teacher = await _userService.GetTeacherByUserIdAsync(userId);
            if (teacher == null) return NotFound("Teacher profile not found.");

            return Ok(teacher);
        }

        /// <summary>
        /// Cập nhật thông tin cá nhân (SĐT, Email, Tên).
        /// </summary>
        [HttpPut("my-profile")]
        [Authorize(Roles = "Teacher, Admin, Student")]
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateTeacherDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var teacher = await _userService.GetTeacherByUserIdAsync(userId!);
            if (teacher == null) return NotFound();

            // Gọi hàm update cũ nhưng dùng ID của chính mình
            var (isSuccess, message) = await _userService.UpdateTeacherAsync(teacher.Id, dto);

            if (!isSuccess) return BadRequest(new { message });
            return NoContent();
        }

        /// <summary>
        /// Đổi mật khẩu cá nhân.
        /// </summary>
        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            // 1. Kiểm tra mật khẩu cũ
            var isOldPasswordCorrect = await _userService.CheckPasswordAsync(userId, dto.OldPassword);
            if (!isOldPasswordCorrect)
            {
                return BadRequest(new { message = "Mật khẩu cũ không chính xác." });
            }

            // 2. Đổi mật khẩu mới (Dùng hàm Reset đã có)
            await _userService.ResetPasswordAsync(userId, dto.NewPassword);

            return Ok(new { message = "Đổi mật khẩu thành công." });
        }

        #endregion
    }
}