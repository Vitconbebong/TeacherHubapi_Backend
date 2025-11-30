#region Usings
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeacherHub.Api.Dtos; // Đảm bảo bạn có using Dtos.AI ở đây nếu GenerateExamDto ở đó
using TeacherHub.Api.Dtos.AI; // Đảm bảo using này tồn tại
using TeacherHub.Api.Services;
#endregion

namespace TeacherHub.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Teacher,Admin")] // Cho cả Giáo viên và Admin
    public class AiController : ControllerBase
    {
        #region Fields

        private readonly IAiService _aiService;

        #endregion

        #region Constructor

        public AiController(IAiService aiService)
        {
            _aiService = aiService;
        }

        #endregion

        #region Public API Endpoints

        /// <summary>
        /// Generates a new exam and saves to history.
        /// </summary>
        [HttpPost("generate-exam")]
        public async Task<IActionResult> GenerateExam([FromBody] GenerateExamDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var (isSuccess, data) = await _aiService.GenerateExamAsync(dto, userId);

            if (!isSuccess)
            {
                // data lúc này là string (ErrorMessage)
                return StatusCode(500, new { message = data });
            }

            // data lúc này là đối tượng AiExamResponseDto
            return Ok(data); // <-- TRẢ VỀ JSON CHO FRONTEND
        }

        /// <summary>
        /// Generates a new lesson plan and saves to history.
        /// </summary>
        [HttpPost("generate-lessonplan")]
        public async Task<IActionResult> GenerateLessonPlan([FromBody] GenerateLessonPlanDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var (isSuccess, data) = await _aiService.GenerateLessonPlanAsync(dto, userId);

            if (!isSuccess)
            {
                return StatusCode(500, new { message = data });
            }

            // Trả về text (Markdown)
            return Ok(new { generatedContent = data });
        }

        /// <summary>
        /// Gets the current user's AI generation history.
        /// </summary>
        [HttpGet("my-history")]
        public async Task<IActionResult> GetMyHistory()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var history = await _aiService.GetMyAiHistoryAsync(userId);
            return Ok(history);
        }

        /// <summary>
        /// Sends a message to the conversational AI. (MỚI)
        /// </summary>
        [HttpPost("chat")]
        public async Task<IActionResult> ChatWithAi([FromBody] ChatAiDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // (Không cần UserId vì chúng ta không lưu lịch sử chat này)
            var (isSuccess, data) = await _aiService.GenerateChatResponseAsync(dto);

            if (!isSuccess)
            {
                return StatusCode(500, new { message = data });
            }

            // Trả về text (Markdown)
            return Ok(new { generatedContent = data });
        }
        #endregion
    }
}