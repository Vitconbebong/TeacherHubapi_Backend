#region Usings
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeacherHub.Api.Dtos;
using TeacherHub.Api.Models; // <-- Cần dùng cho `(Announcement)data`
using TeacherHub.Api.Services;
#endregion

namespace TeacherHub.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Yêu cầu đăng nhập cho TẤT CẢ endpoint
    public class AnnouncementsController : ControllerBase
    {
        #region Fields

        private readonly ICommunicationService _commService;

        #endregion

        #region Constructor

        public AnnouncementsController(ICommunicationService commService)
        {
            _commService = commService;
        }

        #endregion

        #region Public API Endpoints

        /// <summary>
        /// Tạo thông báo mới. (Chỉ Admin)
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> CreateAnnouncement([FromBody] CreateAnnouncementDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var authorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(authorId))
            {
                return Unauthorized(); // Sẽ không xảy ra nếu [Authorize] hoạt động
            }

            var (isSuccess, data) = await _commService.CreateAnnouncementAsync(dto, authorId);

            if (!isSuccess)
            {
                return BadRequest(new { message = data }); // e.g., "Invalid TargetId"
            }

            return CreatedAtAction(nameof(GetAnnouncementById), new { id = ((Announcement)data).Id }, data);
        }

        /// <summary>
        /// Lấy thông báo theo ID. (Tất cả các vai trò)
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAnnouncementById(string id)
        {
            var announcement = await _commService.GetAnnouncementByIdAsync(id);
            if (announcement == null)
            {
                return NotFound();
            }
            // TODO: (Nâng cao) Kiểm tra xem user này có quyền đọc thông báo này không
            return Ok(announcement);
        }

        /// <summary>
        // Lấy TẤT CẢ thông báo (kể cả của lớp/tổ khác). (Chỉ Admin)
        /// </summary>
        [HttpGet("all")]
        [Authorize(Roles = "Admin, Teacher")]
        public async Task<IActionResult> GetAllAnnouncements()
        {
            var announcements = await _commService.GetAllAnnouncementsAsync();
            return Ok(announcements);
        }

        /// <summary>
        /// Lấy các thông báo liên quan đến tôi (Global + Lớp/Tổ). (Student, Teacher)
        /// </summary>
        [HttpGet("my")]
        [Authorize(Roles = "Student,Teacher")]
        public async Task<IActionResult> GetMyAnnouncements()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(userRole))
            {
                return Unauthorized();
            }

            var announcements = await _commService.GetMyAnnouncementsAsync(userRole, userId);
            return Ok(announcements);
        }

        /// <summary>
        /// Xóa thông báo. (Chỉ Admin)
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin, Teacher")]
        public async Task<IActionResult> DeleteAnnouncement(string id)
        {
            var announcement = await _commService.GetAnnouncementByIdAsync(id);
            if (announcement == null)
            {
                return NotFound();
            }

            var success = await _commService.DeleteAnnouncementAsync(id);
            if (!success)
            {
                return BadRequest(new { message = "Failed to delete announcement." });
            }

            return NoContent();
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin, Teacher")]
        public async Task<IActionResult> UpdateAnnouncement(string id, [FromBody] UpdateAnnouncementDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var announcement = await _commService.GetAnnouncementByIdAsync(id);
            if (announcement == null) return NotFound();

            // Check quyền sở hữu
            if (User.IsInRole("Teacher"))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (announcement.AuthorId != userId) return Forbid();
            }

            var success = await _commService.UpdateAnnouncementAsync(id, dto.Title, dto.Content);
            if (!success) return BadRequest(new { message = "Failed to update." });

            return NoContent();
        }

        #endregion
    }
}