#region Usings
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeacherHub.Api.Dtos;
using TeacherHub.Api.Services;
#endregion

namespace TeacherHub.Api.Controllers
{
    [Route("api/classes")] // Sửa route để phù hợp với việc quản lý nhiều lớp
    [ApiController]
    [Authorize(Roles = "Teacher")]
    public class MyClassController : ControllerBase
    {
        #region Fields // <--- SỬA LỖI COMPILER: Thêm các dependencies bị thiếu
        private readonly IMyClassService _myClassService;
        private readonly IUserService _userService;
        private readonly ISchoolService _schoolService;
        #endregion

        #region Constructor
        public MyClassController(IMyClassService myClassService, IUserService userService, ISchoolService schoolService)
        {
            _myClassService = myClassService;
            _userService = userService;
            _schoolService = schoolService;
        }
        #endregion

        #region Public API Endpoints (Tutoring Model)

        /// <summary>
        /// Gets the list of students in a SPECIFIC class owned by the teacher.
        /// Route: GET /api/classes/{classId}/students
        /// </summary>
        [HttpGet("{classId}/students")]
        public async Task<IActionResult> GetStudentsByClass(string classId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            // 1. Check ownership
            var classRoom = await _schoolService.GetClassRoomByIdAsync(classId);
            if (classRoom == null || classRoom.HomeroomTeacherId == null)
            {
                return NotFound(new { message = "ClassRoom not found or not assigned a teacher." });
            }

            var teacher = await _userService.GetTeacherByUserIdAsync(userId);
            if (teacher == null || classRoom.HomeroomTeacherId != teacher.Id)
            {
                return Forbid("You are not the owner of this class.");
            }

            // 2. Get students for that class
            // (Giả định IMyClassService có thể dùng để lấy student theo ClassId)
            var students = await _myClassService.GetStudentsInMyClassAsync(classId);
            return Ok(students);
        }

        /// <summary>
        /// Adds a new student to a SPECIFIC class owned by the teacher.
        /// Route: POST /api/classes/students (Giữ nguyên vì Frontend đã gọi endpoint này)
        /// </summary>
        [HttpPost("students")]
        public async Task<IActionResult> AddStudent([FromBody] TeacherCreateStudentDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var teacher = await _userService.GetTeacherByUserIdAsync(userId);
            if (teacher == null) return Unauthorized("Teacher profile not found.");

            // QUAN TRỌNG: Kiểm tra quyền sở hữu lớp
            var classRoom = await _schoolService.GetClassRoomByIdAsync(dto.ClassRoomId);
            if (classRoom == null || classRoom.HomeroomTeacherId != teacher.Id)
            {
                return Forbid("You are not the owner of this class.");
            }

            // Gọi service thêm học sinh
            var (isSuccess, data) = await _myClassService.AddStudentToMyClassAsync(dto, dto.ClassRoomId);

            if (!isSuccess)
            {
                return BadRequest(new { message = data });
            }

            // Lưu ý: Endpoint này không còn liên quan đến GetMyClassStudents nữa
            return CreatedAtAction(nameof(GetStudentsByClass), new { classId = dto.ClassRoomId }, data);
        }

        /// <summary>
        /// Updates a student's information within a SPECIFIC class.
        /// Route: PUT /api/classes/{classId}/students/{studentId}
        /// </summary>
        [HttpPut("{classId}/students/{studentId}")]
        public async Task<IActionResult> UpdateStudentByClass(string classId, string studentId, [FromBody] TeacherUpdateStudentDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            // 1. Check ownership
            var classRoom = await _schoolService.GetClassRoomByIdAsync(classId);
            var teacher = await _userService.GetTeacherByUserIdAsync(userId);
            if (classRoom == null || teacher == null || classRoom.HomeroomTeacherId != teacher.Id)
            {
                return Forbid("You are not the owner of this class.");
            }

            // 2. Call the service to update
            var (isSuccess, message) = await _myClassService.UpdateStudentInMyClassAsync(studentId, dto, classId);

            if (!isSuccess)
            {
                return NotFound(new { message });
            }

            return NoContent();
        }

        /// <summary>
        /// Removes a student from a SPECIFIC class.
        /// Route: DELETE /api/classes/{classId}/students/{studentId}
        /// </summary>
        [HttpDelete("{classId}/students/{studentId}")]
        public async Task<IActionResult> RemoveStudentByClass(string classId, string studentId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            // 1. Check ownership
            var classRoom = await _schoolService.GetClassRoomByIdAsync(classId);
            var teacher = await _userService.GetTeacherByUserIdAsync(userId);
            if (classRoom == null || teacher == null || classRoom.HomeroomTeacherId != teacher.Id)
            {
                return Forbid("You are not the owner of this class.");
            }

            // 2. Call the service to remove
            var (isSuccess, message) = await _myClassService.RemoveStudentFromMyClassAsync(studentId, classId);

            if (!isSuccess)
            {
                return NotFound(new { message });
            }

            return NoContent();
        }

        /// <summary>
        /// Resets a student's (parent's) password.
        /// </summary>
        [HttpPatch("students/{studentId}/reset-password")]
        public async Task<IActionResult> ResetPassword(string studentId, [FromBody] ResetPasswordDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            // 1. Lấy thông tin lớp chủ nhiệm (hoặc lớp sở hữu)
            // Lưu ý: Với logic mới "1 GV - Nhiều lớp", bạn có thể cần gửi classId lên từ client 
            // hoặc tìm lớp của HS này để check quyền. 
            // Để đơn giản và an toàn, ta sẽ tìm xem HS này thuộc lớp nào, và lớp đó có phải của GV này không.

            var student = await _userService.GetStudentByIdAsync(studentId);
            if (student == null) return NotFound("Student not found.");

            var classRoom = await _schoolService.GetClassRoomByIdAsync(student.ClassRoomId);
            var teacher = await _userService.GetTeacherByUserIdAsync(userId);

            if (classRoom == null || teacher == null || classRoom.HomeroomTeacherId != teacher.Id)
            {
                return Forbid("You are not the owner of this student's class.");
            }

            // 2. Gọi service reset
            var (isSuccess, message) = await _myClassService.ResetStudentPasswordAsync(studentId, student.ClassRoomId, dto.NewPassword);

            if (!isSuccess) return BadRequest(new { message });

            return Ok(new { message = $"Password has been reset to '{(string.IsNullOrEmpty(dto.NewPassword) ? "123456" : dto.NewPassword)}'" });
        }
        #endregion

        // Lưu ý: Các hàm cũ (GetMyClass, GetMyClassStudents) đã bị loại bỏ vì không còn phù hợp
    }
}