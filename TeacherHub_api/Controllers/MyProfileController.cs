#region Usings
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeacherHub.Api.Services;
#endregion

namespace TeacherHub.Api.Controllers
{
    [Route("api/my-profile")] // Route: /api/my-profile
    [ApiController]
    [Authorize(Roles = "Student")]
    public class MyProfileController : ControllerBase
    {
        #region Fields

        private readonly IMyProfileService _myProfileService;
        private readonly IScoreService _scoreService;
        private readonly ITimetableService _timetableService;
        private readonly ICommunicationService _commService;

        #endregion

        #region Constructor

        public MyProfileController(
            IMyProfileService myProfileService,
            IScoreService scoreService,
            ITimetableService timetableService,
            ICommunicationService commService)
        {
            _myProfileService = myProfileService;
            _scoreService = scoreService;
            _timetableService = timetableService;
            _commService = commService;
        }

        #endregion

        #region Public API Endpoints (Parent Only)

        /// <summary>
        /// Gets the profile of the logged-in parent's child.
        /// </summary>
        [HttpGet("student")] // Route: GET /api/my-profile/student
        public async Task<IActionResult> GetMyStudentProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var studentProfile = await _myProfileService.GetMyStudentProfileAsync(userId);
            if (studentProfile == null)
            {
                return NotFound(new { message = "No student profile linked to this account." });
            }

            return Ok(studentProfile);
        }

        /// <summary>
        /// Gets all scores for the logged-in parent's child.
        /// </summary>
        [HttpGet("scores")] // Route: GET /api/my-profile/scores
        public async Task<IActionResult> GetMyScores()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var studentProfile = await _myProfileService.GetMyStudentProfileAsync(userId!);
            if (studentProfile == null)
            {
                return NotFound(new { message = "Student profile not found." });
            }

            var scores = await _scoreService.GetScoresForStudentAsync(studentProfile.Id);
            return Ok(scores);
        }

        /// <summary>
        /// Gets announcements relevant to the parent (Global + Class).
        /// </summary>
        [HttpGet("announcements")] // Route: GET /api/my-profile/announcements
        public async Task<IActionResult> GetMyAnnouncements()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            var announcements = await _commService.GetMyAnnouncementsAsync(userRole!, userId!);
            return Ok(announcements);
        }

        /// <summary>
        /// Gets the timetable for the logged-in parent's child.
        /// </summary>
        [HttpGet("timetable")] // Route: GET /api/my-profile/timetable
        public async Task<IActionResult> GetMyTimetable()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var studentProfile = await _myProfileService.GetMyStudentProfileAsync(userId!);
            if (studentProfile == null)
            {
                return NotFound(new { message = "Student profile not found." });
            }

            // 1. Find the currently active (published) timetable
            var publishedTimetables = (await _timetableService.GetAllTimetablesAsync())
                                      .Where(t => t.IsPublished)
                                      .OrderByDescending(t => t.CreatedAt)
                                      .FirstOrDefault();

            if (publishedTimetables == null)
            {
                return NotFound(new { message = "No published timetable found." });
            }

            // 2. Get the lessons for that timetable and class
            var lessons = await _timetableService.GetTimetableForClassAsync(
                publishedTimetables.Id,
                studentProfile.ClassRoomId
            );

            return Ok(new { timetableInfo = publishedTimetables, lessons = lessons });
        }

        #endregion
    }
}