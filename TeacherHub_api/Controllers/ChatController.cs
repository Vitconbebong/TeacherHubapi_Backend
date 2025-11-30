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
    [Authorize]
    public class ChatController : ControllerBase
    {
        #region Fields
        private readonly ICommunicationService _commService;
        private readonly IUserService _userService;
        private readonly ISchoolService _schoolService;
        private readonly IMyClassService _myClassService; // Dùng để lấy DS học sinh
        #endregion

        #region Constructor
        public ChatController(
            ICommunicationService commService,
            IUserService userService,
            ISchoolService schoolService,
            IMyClassService myClassService)
        {
            _commService = commService;
            _userService = userService;
            _schoolService = schoolService;
            _myClassService = myClassService;
        }
        #endregion

        #region Public API Endpoints

        /// <summary>
        /// Lấy lịch sử tin nhắn với một người dùng cụ thể.
        /// </summary>
        [HttpGet("history/{targetUserId}")]
        public async Task<IActionResult> GetChatHistory(string targetUserId)
        {
            var myUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (myUserId == null) return Unauthorized();

            var history = await _commService.GetMessageHistoryAsync(myUserId, targetUserId);
            return Ok(history);
        }

        /// <summary>
        /// Lấy danh sách liên hệ (Danh bạ) để chat.
        /// </summary>
        [HttpGet("contacts")]
        public async Task<IActionResult> GetContacts()
        {
            var myUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (myUserId == null) return Unauthorized();

            var contacts = new List<ChatContactDto>();

            // 1. Nếu là GIÁO VIÊN: Lấy danh sách tất cả Phụ huynh/Học sinh trong các lớp mình dạy
            if (User.IsInRole("Teacher"))
            {
                // Lấy thông tin giáo viên
                var teacher = await _userService.GetTeacherByUserIdAsync(myUserId);
                if (teacher != null)
                {
                    // Lấy tất cả lớp do GV này chủ nhiệm
                    var myClasses = (await _schoolService.GetClassRoomsAsync())
                                    .Where(c => c.HomeroomTeacherId == teacher.Id)
                                    .ToList();

                    foreach (var classroom in myClasses)
                    {
                        // Lấy học sinh trong từng lớp
                        var students = await _myClassService.GetStudentsInMyClassAsync(classroom.Id);
                        foreach (var student in students)
                        {
                            // Thêm phụ huynh vào danh bạ (userId của StudentDto chính là User ID của phụ huynh)
                            // Tránh trùng lặp nếu 1 PH có nhiều con
                            if (!contacts.Any(c => c.UserId == student.UserId))
                            {
                                contacts.Add(new ChatContactDto
                                {
                                    UserId = student.UserId,
                                    FullName = student.ParentFullName, // Chat với Phụ huynh
                                    AvatarUrl = null, // Sau này có thể thêm
                                    Role = "Parent",
                                    SubInfo = $"PH em {student.StudentFullName} - Lớp {classroom.Name}"
                                });
                            }
                        }
                    }
                }
            }
            // 2. Nếu là HỌC SINH (PHỤ HUYNH): Lấy thông tin Giáo viên chủ nhiệm
            else if (User.IsInRole("Student"))
            {
                var studentProfile = await _userService.GetStudentByUserIdAsync(myUserId);
                if (studentProfile != null)
                {
                    var classroom = await _schoolService.GetClassRoomByIdAsync(studentProfile.ClassRoomId);
                    if (classroom != null && classroom.HomeroomTeacherId != null)
                    {
                        var teacher = await _userService.GetTeacherByIdAsync(classroom.HomeroomTeacherId);
                        if (teacher != null)
                        {
                            var teacherUser = await _userService.GetUserByIdAsync(teacher.UserId);
                            if (teacherUser != null)
                            {
                                contacts.Add(new ChatContactDto
                                {
                                    UserId = teacherUser.Id,
                                    FullName = teacherUser.FullName,
                                    Role = "Teacher",
                                    SubInfo = $"GVCN Lớp {classroom.Name}"
                                });
                            }
                        }
                    }
                }
            }

            return Ok(contacts);
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0) return BadRequest("No file uploaded.");

            // 1. Tạo tên file duy nhất
            var fileName = $"{Guid.NewGuid()}_{file.FileName}";

            // 2. Đường dẫn lưu (Trong thư mục wwwroot/uploads)
            // Đảm bảo bạn đã tạo thư mục "wwwroot/uploads" trong dự án
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", fileName);

            // 3. Lưu file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // 4. Trả về URL (Giả sử host là localhost:7135)
            // Bạn cần cấu hình app.UseStaticFiles() trong Program.cs
            var fileUrl = $"{Request.Scheme}://{Request.Host}/uploads/{fileName}";

            return Ok(new { url = fileUrl });
        }

        #endregion
    }

    // DTO đơn giản cho danh bạ chat
    public class ChatContactDto
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }
        public string? SubInfo { get; set; } // Ví dụ: "Lớp Toán 9A"
    }
}