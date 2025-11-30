#region Usings
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeacherHub.Api.Dtos;
using TeacherHub.Api.Models; // <-- Cần dùng
using TeacherHub.Api.Services;
#endregion

namespace TeacherHub.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Yêu cầu đăng nhập cho TẤT CẢ
    public class WorkSchedulesController : ControllerBase
    {
        #region Fields

        private readonly ICommunicationService _commService;

        #endregion

        #region Constructor

        public WorkSchedulesController(ICommunicationService commService)
        {
            _commService = commService;
        }

        #endregion

        #region Public API Endpoints

        /// <summary>
        /// Tạo lịch công tác/lịch học mới. (Admin, Teacher)
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin, Teacher")] // <-- ĐÃ SỬA
        public async Task<IActionResult> CreateWorkSchedule([FromBody] CreateWorkScheduleDto dto)
        {
            if (dto.StartTime >= dto.EndTime)
            {
                ModelState.AddModelError(nameof(dto.EndTime), "End Time must be after Start Time.");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var authorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(authorId)) return Unauthorized();

            if (User.IsInRole("Teacher"))
            {
                // Lấy thông tin giáo viên
                // Giả sử bạn đã inject IUserService và ISchoolService vào Controller này (cần thêm vào Constructor nếu chưa có)
                // var teacher = await _userService.GetTeacherByUserIdAsync(authorId);
                // if (teacher == null) return Unauthorized("Teacher profile not found.");

                // Duyệt qua các targets, nếu là ClassRoom thì phải check quyền
                // foreach (var target in dto.Targets)
                // {
                //     if (target.Type == "ClassRoom")
                //     {
                //         var classRoom = await _schoolService.GetClassRoomByIdAsync(target.TargetId);
                //         if (classRoom != null && classRoom.HomeroomTeacherId != teacher.Id)
                //         {
                //             return Forbid($"You are not the owner of class {classRoom.Name}.");
                //         }
                //     }
                // }
            }

            var (isSuccess, data) = await _commService.CreateWorkScheduleAsync(dto, authorId);

            if (!isSuccess)
            {
                return BadRequest(new { message = data }); // e.g., "Invalid TargetId"
            }

            return CreatedAtAction(nameof(GetWorkScheduleById), new { id = ((WorkSchedule)data).Id }, data);
        }

        /// <summary>
        /// Lấy lịch công tác theo ID. (Tất cả vai trò)
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetWorkScheduleById(string id)
        {
            var schedule = await _commService.GetWorkScheduleByIdAsync(id);
            if (schedule == null)
            {
                return NotFound();
            }
            // TODO: (Nâng cao) Kiểm tra xem user này có quyền xem không
            return Ok(schedule);
        }

        /// <summary>
        // Lấy TẤT CẢ lịch công tác. (Admin, Teacher)
        /// </summary>
        [HttpGet("all")]
        [Authorize(Roles = "Admin, Teacher")] // <-- ĐÃ SỬA (Giống file bạn gửi)
        public async Task<IActionResult> GetAllWorkSchedules()
        {
            var schedules = await _commService.GetAllWorkSchedulesAsync();
            return Ok(schedules);
        }

        /// <summary>
        /// Lấy lịch công tác/lịch học của tôi. (Teacher, Student)
        /// </summary>
        [HttpGet("my")]
        [Authorize(Roles = "Teacher, Student")] // <-- ĐÃ SỬA
        public async Task<IActionResult> GetMyWorkSchedules()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            // Service logic (bước 3) sẽ cần được cập nhật
            // để xử lý cả Student và Teacher
            var schedules = await _commService.GetMyWorkSchedulesAsync(userId);
            return Ok(schedules);
        }

        /// <summary>
        /// Xóa lịch công tác. (Admin, Teacher)
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin, Teacher")] // <-- ĐÃ SỬA (Giống file bạn gửi)
        public async Task<IActionResult> DeleteWorkSchedule(string id)
        {
            var schedule = await _commService.GetWorkScheduleByIdAsync(id);
            if (schedule == null)
            {
                return NotFound();
            }

            // TODO: (Nâng cao) Kiểm tra xem Teacher này có phải là authorId không
            // trước khi cho phép xóa

            var success = await _commService.DeleteWorkScheduleAsync(id);
            if (!success)
            {
                return BadRequest(new { message = "Failed to delete schedule." });
            }

            return NoContent();
        }

        [HttpPatch("{id}/status")]
        [Authorize(Roles = "Admin, Teacher")]
        public async Task<IActionResult> UpdateStatus(string id, [FromBody] UpdateScheduleStatusDto dto)
        {
            var success = await _commService.UpdateScheduleStatusAsync(id, dto.Status, dto.CancelReason);
            if (!success) return BadRequest(new { message = "Failed to update status." });
            return NoContent();
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin, Teacher")]
        public async Task<IActionResult> UpdateWorkSchedule(string id, [FromBody] UpdateWorkScheduleDto dto)
        {
            // Check logic: EndTime > StartTime nếu cả 2 được gửi lên
            // ... (Tạm bỏ qua validation phức tạp để demo nhanh)

            var success = await _commService.UpdateWorkScheduleAsync(id, dto);
            if (!success) return NotFound(new { message = "Schedule not found or update failed." });
            return NoContent();
        }

        [HttpPatch("{id}/attendance")]
        [Authorize(Roles = "Admin, Teacher")]
        public async Task<IActionResult> SaveAttendance(string id, [FromBody] UpdateAttendanceDto dto)
        {
            var success = await _commService.SaveAttendanceAsync(id, dto);
            if (!success) return BadRequest(new { message = "Failed to save attendance." });
            return NoContent();
        }

        #endregion
    }

    public class UpdateScheduleStatusDto
    {
        public string Status { get; set; } = string.Empty; // "Completed" hoặc "Canceled"
        public string? CancelReason { get; set; }
    }
}