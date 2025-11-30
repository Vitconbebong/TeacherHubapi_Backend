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
    [Authorize]
    public class TimetablesController : ControllerBase
    {
        #region Fields

        private readonly ITimetableService _timetableService;
        private readonly IUserService _userService;

        #endregion

        #region Constructor

        public TimetablesController(ITimetableService timetableService, IUserService userService)
        {
            _timetableService = timetableService;
            _userService = userService;
        }

        #endregion

        #region Admin Endpoints

        /// <summary>
        /// Creates a new (empty) Timetable version. (Admin Only)
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin, Teacher")]
        public async Task<IActionResult> CreateTimetable([FromBody] CreateTimetableDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var newTimetable = await _timetableService.CreateTimetableAsync(dto);
            return CreatedAtAction(nameof(GetTimetableById), new { id = newTimetable.Id }, newTimetable);
        }

        /// <summary>
        /// Gets a list of all Timetable versions. (Admin Only)
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin, Teacher")]
        public async Task<IActionResult> GetAllTimetables()
        {
            var timetables = await _timetableService.GetAllTimetablesAsync();
            return Ok(timetables);
        }

        /// <summary>
        /// Triggers the automatic generation algorithm. (Admin Only)
        /// </summary>
        [HttpPost("{id}/generate")]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> GenerateTimetable(string id)
        {
            var timetable = await _timetableService.GetTimetableByIdAsync(id);
            if (timetable == null) return NotFound(new { message = "Timetable not found." });

            var (isSuccess, message) = await _timetableService.GenerateTimetableDataAsync(id);
            if (!isSuccess)
            {
                return BadRequest(new { message });
            }

            return Ok(new { message });
        }

        /// <summary>
        /// Publishes or unpublishes a timetable. (Admin Only)
        /// </summary>
        [HttpPatch("{id}/publish")]
        [Authorize(Roles = "Admin, Teacher")]
        public async Task<IActionResult> PublishTimetable(string id, [FromQuery] bool publish = true)
        {
            var timetable = await _timetableService.GetTimetableByIdAsync(id);
            if (timetable == null) return NotFound(new { message = "Timetable not found." });

            await _timetableService.PublishTimetableAsync(id, publish);
            return NoContent();
        }

        #endregion

        #region View Endpoints (For All Roles)

        /// <summary>
        /// Gets a specific Timetable version by ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTimetableById(string id)
        {
            var timetable = await _timetableService.GetTimetableByIdAsync(id);
            if (timetable == null) return NotFound();
            // TODO: Chỉ trả về nếu timetable.IsPublished == true (nếu role không phải Admin)
            return Ok(timetable);
        }

        /// <summary>
        /// Gets the schedule for a specific class.
        /// </summary>
        [HttpGet("{id}/class/{classRoomId}")]
        public async Task<IActionResult> GetClassSchedule(string id, string classRoomId)
        {
            // TODO: Kiểm tra TKB đã publish chưa
            var lessons = await _timetableService.GetTimetableForClassAsync(id, classRoomId);
            return Ok(lessons);
        }

        /// <summary>
        /// Gets the schedule for the currently logged-in teacher. (Teacher Only)
        /// </summary>
        [HttpGet("{id}/my-schedule")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GetMySchedule(string id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            // Dùng hàm mới đã thêm ở Bước 5
            var teacherProfile = await _userService.GetTeacherByUserIdAsync(userId);
            if (teacherProfile == null)
            {
                return NotFound(new { message = "Teacher profile not found for this user." });
            }

            var lessons = await _timetableService.GetTimetableForTeacherAsync(id, teacherProfile.Id);
            return Ok(lessons);
        }

        #endregion
    }
}