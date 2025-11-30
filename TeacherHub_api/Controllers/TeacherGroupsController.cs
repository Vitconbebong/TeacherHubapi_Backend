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
    public class TeacherGroupsController : ControllerBase
    {
        #region Fields

        private readonly ISchoolService _schoolService;

        #endregion

        #region Constructor

        public TeacherGroupsController(ISchoolService schoolService)
        {
            _schoolService = schoolService;
        }

        #endregion

        #region Public API Endpoints (Admin Only)

        /// <summary>
        /// Gets a list of all teacher groups.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllTeacherGroups()
        {
            var groups = await _schoolService.GetTeacherGroupsAsync();
            return Ok(groups);
        }

        /// <summary>
        /// Gets a single teacher group by its ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTeacherGroupById(string id)
        {
            var group = await _schoolService.GetTeacherGroupByIdAsync(id);
            if (group == null)
            {
                return NotFound();
            }
            return Ok(group);
        }

        /// <summary>
        /// Creates a new teacher group.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateTeacherGroup([FromBody] CreateTeacherGroupDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check if name already exists
            var existing = await _schoolService.GetTeacherGroupByNameAsync(dto.Name);
            if (existing != null)
            {
                return BadRequest(new { message = $"TeacherGroup Name '{dto.Name}' already exists." });
            }

            var newGroup = await _schoolService.CreateTeacherGroupAsync(dto);

            return CreatedAtAction(nameof(GetTeacherGroupById), new { id = newGroup.Id }, newGroup);
        }

        /// <summary>
        /// Updates an existing teacher group.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTeacherGroup(string id, [FromBody] UpdateTeacherGroupDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var group = await _schoolService.GetTeacherGroupByIdAsync(id);
            if (group == null)
            {
                return NotFound(new { message = "TeacherGroup not found." });
            }

            // Check if new name is already taken (by another group)
            var existingName = await _schoolService.GetTeacherGroupByNameAsync(dto.Name);
            if (existingName != null && existingName.Id != id)
            {
                return BadRequest(new { message = $"TeacherGroup Name '{dto.Name}' already exists." });
            }

            var success = await _schoolService.UpdateTeacherGroupAsync(id, dto);
            if (!success)
            {
                return BadRequest(new { message = "Failed to update teacher group." });
            }

            return NoContent(); // 204 No Content
        }

        /// <summary>
        /// Deletes a teacher group by its ID.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTeacherGroup(string id)
        {
            var group = await _schoolService.GetTeacherGroupByIdAsync(id);
            if (group == null)
            {
                return NotFound(new { message = "TeacherGroup not found." });
            }

            var success = await _schoolService.DeleteTeacherGroupAsync(id);
            if (!success)
            {
                return BadRequest(new { message = "Failed to delete teacher group." });
            }

            return NoContent(); // 204 No Content
        }

        #endregion
    }
}