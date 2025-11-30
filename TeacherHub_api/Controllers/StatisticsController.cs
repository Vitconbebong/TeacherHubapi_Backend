#region Usings
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeacherHub.Api.Services;
#endregion

namespace TeacherHub.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Teacher")]
    public class StatisticsController : ControllerBase
    {
        private readonly IStatisticsService _statisticsService;

        public StatisticsController(IStatisticsService service)
        {
            _statisticsService = service;
        }

        /// <summary>
        /// Lấy số liệu tổng quan cho Dashboard chính (KPIs, Biểu đồ sĩ số, Lịch hôm nay).
        /// </summary>
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var data = await _statisticsService.GetDashboardAsync(userId);

            // Nếu không tìm thấy giáo viên (data null), trả về Unauthorized hoặc NotFound
            if (data == null) return Unauthorized("Teacher profile not found.");

            return Ok(data);
        }

        /// <summary>
        /// Lấy thống kê chi tiết của một lớp cụ thể (Điểm TB, Chuyên cần...).
        /// </summary>
        [HttpGet("class/{classId}")]
        public async Task<IActionResult> GetClassDashboardStats(string classId)
        {

            var data = await _statisticsService.GetClassDashboardAsync(classId);
            return Ok(data);
        }
    }
}