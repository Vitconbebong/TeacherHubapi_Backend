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
    public class LessonPlansController : ControllerBase
    {
        #region Fields

        private readonly ITeachingMaterialService _materialService;
        private readonly IUserService _userService;

        #endregion

        #region Constructor

        public LessonPlansController(ITeachingMaterialService materialService, IUserService userService)
        {
            _materialService = materialService;
            _userService = userService;
        }

        #endregion

        #region Teacher Endpoints

        /// <summary>
        /// Uploads a new lesson plan.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateLessonPlan([FromForm] CreateLessonPlanDto dto)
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

            var (isSuccess, data) = await _materialService.CreateLessonPlanAsync(dto, teacherProfile.Id);

            if (!isSuccess)
            {
                return BadRequest(new { message = data });
            }

            return CreatedAtAction(nameof(GetLessonPlanById), new { id = ((LessonPlan)data).Id }, data);
        }

        /// <summary>
        /// Gets all lesson plans for the currently logged-in teacher.
        /// </summary>
        [HttpGet("my")]
        public async Task<IActionResult> GetMyLessonPlans()
        {
            var teacherProfile = await _userService.GetTeacherByUserIdAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (teacherProfile == null)
            {
                return Forbid("You are not a valid teacher.");
            }

            var plans = await _materialService.GetMyLessonPlansAsync(teacherProfile.Id);
            return Ok(plans);
        }

        /// <summary>
        /// Gets a specific lesson plan by ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetLessonPlanById(string id)
        {
            var plan = await _materialService.GetLessonPlanByIdAsync(id);
            if (plan == null) return NotFound();

            // Authorization: Check if user is owner or Admin
            var teacherProfile = await _userService.GetTeacherByUserIdAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (teacherProfile == null || plan.TeacherId != teacherProfile.Id)
            {
                // (We can also allow Admins to see)
                if (!User.IsInRole("Admin"))
                {
                    return Forbid("You are not the owner of this lesson plan.");
                }
            }

            return Ok(plan);
        }

        /// <summary>
        /// Deletes a lesson plan (and its file).
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLessonPlan(string id)
        {
            var teacherProfile = await _userService.GetTeacherByUserIdAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (teacherProfile == null)
            {
                return Forbid("You are not a valid teacher.");
            }

            var (isSuccess, message) = await _materialService.DeleteLessonPlanAsync(id, teacherProfile.Id);

            if (!isSuccess)
            {
                return NotFound(new { message });
            }

            return NoContent();
        }

        #endregion
    }
}