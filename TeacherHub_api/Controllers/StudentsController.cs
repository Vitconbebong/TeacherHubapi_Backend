#region Usings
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
    public class StudentsController : ControllerBase
    {
        #region Fields

        private readonly IUserService _userService;

        #endregion

        #region Constructor

        public StudentsController(IUserService userService)
        {
            _userService = userService;
        }

        #endregion

        #region Public API Endpoints (Admin Only)

        /// <summary>
        /// Gets a list of all students. Can be filtered by ClassRoomId.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllStudents([FromQuery] string? classRoomId)
        {
            var students = await _userService.GetStudentsAsync(classRoomId);
            return Ok(students);
        }

        /// <summary>
        /// Gets a single student profile by its profile ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(string id)
        {
            var student = await _userService.GetStudentByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }

        /// <summary>
        /// Creates a new student profile and parent account.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateStudent([FromBody] CreateStudentDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var (isSuccess, data) = await _userService.CreateStudentAsync(dto);

            if (!isSuccess)
            {
                return BadRequest(new { message = data }); // e.g., "Username exists"
            }

            // 'data' is the new StudentDto
            return CreatedAtAction(nameof(GetStudentById), new { id = ((StudentDto)data).Id }, data);
        }

        /// <summary>
        /// Updates an existing student's profile and parent's info.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(string id, [FromBody] UpdateStudentDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var (isSuccess, message) = await _userService.UpdateStudentAsync(id, dto);

            if (!isSuccess)
            {
                return NotFound(new { message }); // e.g., "Student profile not found"
            }

            return NoContent(); // 204 No Content
        }

        /// <summary>
        /// Deletes a student's profile and parent's account.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(string id)
        {
            var (isSuccess, message) = await _userService.DeleteStudentAsync(id);

            if (!isSuccess)
            {
                return NotFound(new { message }); // e.g., "Student profile not found"
            }

            return NoContent(); // 204 No Content
        }

        #endregion
    }
}