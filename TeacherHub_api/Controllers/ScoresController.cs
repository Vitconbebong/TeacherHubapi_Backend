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
    [Authorize] // All roles need to be logged in
    public class ScoresController : ControllerBase
    {
        #region Fields

        private readonly IScoreService _scoreService;
        private readonly IUserService _userService;
        private readonly IMyClassService _myClassService;

        #endregion

        #region Constructor

        public ScoresController(IScoreService scoreService, IUserService userService, IMyClassService myClassService)
        {
            _scoreService = scoreService;
            _userService = userService;
            _myClassService = myClassService;
        }

        #endregion

        #region Teacher Endpoints (POST, PUT, DELETE)

        /// <summary>
        /// Creates a new score entry. (Teacher Only)
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> CreateScoreEntry([FromBody] CreateScoreEntryDto dto)
        {
            if (!dto.IsValid())
            {
                return BadRequest(new { message = "You must provide either a ScoreValue or a Comment." });
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Get Teacher Profile ID
            var teacherProfile = await _userService.GetTeacherByUserIdAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (teacherProfile == null)
            {
                return Forbid("You are not a valid teacher.");
            }

            // TODO: Add validation: check if this teacher is allowed to add scores for this student/subject
            // (e.g., is homeroom teacher, or teaches this subject in this class)
            // For now, we allow any teacher to add scores.

            var (isSuccess, data) = await _scoreService.CreateScoreEntryAsync(dto, teacherProfile.Id);

            if (!isSuccess)
            {
                return BadRequest(new { message = data }); // e.g., "StudentId not found"
            }

            return CreatedAtAction(nameof(GetScoreById), new { id = ((ScoreEntry)data).Id }, data);
        }

        /// <summary>
        /// Updates an existing score entry. (Teacher Only)
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> UpdateScoreEntry(string id, [FromBody] UpdateScoreEntryDto dto)
        {
            if (!dto.IsValid())
            {
                return BadRequest(new { message = "You must provide either a ScoreValue or a Comment." });
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var teacherProfile = await _userService.GetTeacherByUserIdAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (teacherProfile == null)
            {
                return Forbid("You are not a valid teacher.");
            }

            var (isSuccess, message) = await _scoreService.UpdateScoreEntryAsync(id, dto, teacherProfile.Id);

            if (!isSuccess)
            {
                return NotFound(new { message });
            }

            return NoContent();
        }

        /// <summary>
        /// Deletes a score entry. (Teacher Only)
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> DeleteScoreEntry(string id)
        {
            var teacherProfile = await _userService.GetTeacherByUserIdAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (teacherProfile == null)
            {
                return Forbid("You are not a valid teacher.");
            }

            var (isSuccess, message) = await _scoreService.DeleteScoreEntryAsync(id, teacherProfile.Id);

            if (!isSuccess)
            {
                return NotFound(new { message });
            }

            return NoContent();
        }

        #endregion

        #region View Endpoints (GET)

        /// <summary>
        /// Gets a single score entry by its ID. (All Roles)
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetScoreById(string id)
        {
            var entry = await _scoreService.GetScoreEntryByIdAsync(id);
            if (entry == null) return NotFound();

            // TODO: Add authorization check (is this user allowed to see this score?)
            return Ok(entry);
        }

        /// <summary>
        /// Gets all scores for a specific student. (Teacher, or Parent of that student)
        /// </summary>
        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetScoresForStudent(string studentId)
        {
            // TODO: Add authorization check
            // 1. If Role is Teacher, allow.
            // 2. If Role is Student (Parent), check if student.UserId == logged-in UserId.

            var entries = await _scoreService.GetScoresForStudentAsync(studentId);
            return Ok(entries);
        }

        /// <summary>
        /// Gets all scores for the teacher's homeroom class. (Teacher Only)
        /// </summary>
        [HttpGet("my-class")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GetScoresForMyClass()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var classRoom = await _myClassService.GetMyHomeroomClassAsync(userId);
            if (classRoom == null)
            {
                return NotFound(new { message = "You are not a homeroom teacher." });
            }

            var entries = await _scoreService.GetScoresForClassAsync(classRoom.Id);
            return Ok(entries);
        }

        #endregion
    }
}