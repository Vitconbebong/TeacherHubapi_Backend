#region Usings
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeacherHub.Api.Dtos;
using TeacherHub.Api.Models;
using TeacherHub.Api.Services;
#endregion

namespace TeacherHub.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Teacher")] // Chỉ Giáo viên
    public class ExamsController : ControllerBase
    {
        #region Fields

        private readonly ITeachingMaterialService _materialService;
        private readonly IUserService _userService;

        #endregion

        #region Constructor

        public ExamsController(ITeachingMaterialService materialService, IUserService userService)
        {
            _materialService = materialService;
            _userService = userService;
        }

        #endregion

        #region Teacher Endpoints

        /// <summary>
        /// Uploads a new exam file.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateExam([FromForm] CreateExamDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var teacherProfile = await _userService.GetTeacherByUserIdAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (teacherProfile == null)
            {
                return Forbid("You are not a valid teacher.");
            }

            var (isSuccess, data) = await _materialService.CreateExamAsync(dto, teacherProfile.Id);

            if (!isSuccess)
            {
                return BadRequest(new { message = data });
            }

            return CreatedAtAction(nameof(GetExamById), new { id = ((Exam)data).Id }, data);
        }

        /// <summary>
        /// Gets all exams for the currently logged-in teacher.
        /// </summary>
        [HttpGet("my")]
        public async Task<IActionResult> GetMyExams()
        {
            var teacherProfile = await _userService.GetTeacherByUserIdAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (teacherProfile == null)
            {
                return Forbid("You are not a valid teacher.");
            }

            var exams = await _materialService.GetMyExamsAsync(teacherProfile.Id);
            return Ok(exams);
        }

        /// <summary>
        /// Gets a specific exam by ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetExamById(string id)
        {
            var exam = await _materialService.GetExamByIdAsync(id);
            if (exam == null) return NotFound();

            var teacherProfile = await _userService.GetTeacherByUserIdAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (teacherProfile == null || exam.TeacherId != teacherProfile.Id)
            {
                if (!User.IsInRole("Admin"))
                {
                    return Forbid("You are not the owner of this exam.");
                }
            }

            return Ok(exam);
        }

        /// <summary>
        /// Deletes an exam (and its file).
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExam(string id)
        {
            var teacherProfile = await _userService.GetTeacherByUserIdAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (teacherProfile == null)
            {
                return Forbid("You are not a valid teacher.");
            }

            var (isSuccess, message) = await _materialService.DeleteExamAsync(id, teacherProfile.Id);

            if (!isSuccess)
            {
                return NotFound(new { message });
            }

            return NoContent();
        }

        #endregion
    }
}