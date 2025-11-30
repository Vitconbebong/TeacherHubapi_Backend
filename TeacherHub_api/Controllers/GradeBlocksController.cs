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
    public class GradeBlocksController : ControllerBase
    {
        #region Fields

        private readonly ISchoolService _schoolService;

        #endregion

        #region Constructor

        public GradeBlocksController(ISchoolService schoolService)
        {
            _schoolService = schoolService;
        }

        #endregion

        #region Public API Endpoints (Admin Only)

        /// <summary>
        /// Gets a list of all grade blocks, sorted by level.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllGradeBlocks()
        {
            var gradeBlocks = await _schoolService.GetGradeBlocksAsync();
            return Ok(gradeBlocks);
        }

        /// <summary>
        /// Gets a single grade block by its ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetGradeBlockById(string id)
        {
            var gradeBlock = await _schoolService.GetGradeBlockByIdAsync(id);
            if (gradeBlock == null)
            {
                return NotFound();
            }
            return Ok(gradeBlock);
        }

        /// <summary>
        /// Creates a new grade block.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateGradeBlock([FromBody] CreateGradeBlockDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check if level already exists
            var existing = await _schoolService.GetGradeBlockByLevelAsync(dto.Level);
            if (existing != null)
            {
                return BadRequest(new { message = $"GradeBlock Level {dto.Level} already exists." });
            }

            var newGradeBlock = await _schoolService.CreateGradeBlockAsync(dto);

            return CreatedAtAction(nameof(GetGradeBlockById), new { id = newGradeBlock.Id }, newGradeBlock);
        }

        /// <summary>
        /// Updates an existing grade block's name.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGradeBlock(string id, [FromBody] UpdateGradeBlockDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var gradeBlock = await _schoolService.GetGradeBlockByIdAsync(id);
            if (gradeBlock == null)
            {
                return NotFound(new { message = "GradeBlock not found." });
            }

            var success = await _schoolService.UpdateGradeBlockAsync(id, dto);
            if (!success)
            {
                return BadRequest(new { message = "Failed to update grade block." });
            }

            return NoContent(); // 204 No Content
        }

        /// <summary>
        /// Deletes a grade block by its ID.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGradeBlock(string id)
        {
            // TODO: Add logic here to check if any ClassRoom is using this GradeBlock.
            // If so, prevent deletion. We will add this later.

            var gradeBlock = await _schoolService.GetGradeBlockByIdAsync(id);
            if (gradeBlock == null)
            {
                return NotFound(new { message = "GradeBlock not found." });
            }

            var success = await _schoolService.DeleteGradeBlockAsync(id);
            if (!success)
            {
                return BadRequest(new { message = "Failed to delete grade block." });
            }

            return NoContent(); // 204 No Content
        }

        #endregion
    }
}