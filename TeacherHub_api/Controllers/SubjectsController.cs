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
    [Authorize(Roles = "Admin")] // <--- BẢO VỆ! CHỈ ADMIN MỚI ĐƯỢC VÀO
    public class SubjectsController : ControllerBase
    {
        #region Fields

        private readonly ISchoolService _schoolService;

        #endregion

        #region Constructor

        public SubjectsController(ISchoolService schoolService)
        {
            _schoolService = schoolService;
        }

        #endregion

        #region Public API Endpoints (Admin Only)

        /// <summary>
        /// Gets a list of all subjects.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllSubjects()
        {
            var subjects = await _schoolService.GetSubjectsAsync();
            return Ok(subjects);
        }

        /// <summary>
        /// Gets a single subject by its ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSubjectById(string id)
        {
            var subject = await _schoolService.GetSubjectByIdAsync(id);
            if (subject == null)
            {
                return NotFound();
            }
            return Ok(subject);
        }

        /// <summary>
        /// Creates a new subject.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateSubject([FromBody] CreateSubjectDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check if code already exists
            var existing = await _schoolService.GetSubjectByCodeAsync(dto.Code);
            if (existing != null)
            {
                return BadRequest(new { message = $"Subject Code '{dto.Code}' already exists." });
            }

            var newSubject = await _schoolService.CreateSubjectAsync(dto);

            // Return a 201 Created response with the location of the new resource
            return CreatedAtAction(nameof(GetSubjectById), new { id = newSubject.Id }, newSubject);
        }

        /// <summary>
        /// Updates an existing subject.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSubject(string id, [FromBody] UpdateSubjectDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var subject = await _schoolService.GetSubjectByIdAsync(id);
            if (subject == null)
            {
                return NotFound(new { message = "Subject not found." });
            }

            var success = await _schoolService.UpdateSubjectAsync(id, dto);
            if (!success)
            {
                return BadRequest(new { message = "Failed to update subject." });
            }

            return NoContent(); // 204 No Content is standard for a successful PUT
        }

        /// <summary>
        /// Deletes a subject by its ID.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSubject(string id)
        {
            var subject = await _schoolService.GetSubjectByIdAsync(id);
            if (subject == null)
            {
                return NotFound(new { message = "Subject not found." });
            }

            var success = await _schoolService.DeleteSubjectAsync(id);
            if (!success)
            {
                return BadRequest(new { message = "Failed to delete subject." });
            }

            return NoContent(); // 204 No Content
        }

        #endregion
    }
}