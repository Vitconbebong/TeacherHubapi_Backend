#region Usings
using System.Security.Claims; // Cần cái này để lấy User ID
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeacherHub.Api.Dtos;
using TeacherHub.Api.Models; // Cần dùng ClassRoom model
using TeacherHub.Api.Services;
#endregion

namespace TeacherHub.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Yêu cầu đăng nhập
    public class ClassRoomsController : ControllerBase
    {
        #region Fields

        private readonly ISchoolService _schoolService;
        private readonly IUserService _userService;

        #endregion

        #region Constructor

        public ClassRoomsController(ISchoolService schoolService, IUserService userService)
        {
            _schoolService = schoolService;
            _userService = userService;
        }

        #endregion

        #region Public API Endpoints

        /// <summary>
        /// Lấy danh sách lớp học.
        /// - Nếu là Admin: Lấy tất cả (có thể lọc theo khối).
        /// - Nếu là Teacher: CHỈ lấy các lớp mình làm chủ nhiệm/quản lý.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin, Teacher")] // Cho phép cả 2
        public async Task<IActionResult> GetAllClassRooms([FromQuery] string? gradeBlockId)
        {
            // 1. Nếu là Admin, giữ logic cũ
            if (User.IsInRole("Admin"))
            {
                if (!string.IsNullOrEmpty(gradeBlockId))
                {
                    var classesByGrade = await _schoolService.GetClassRoomsByGradeBlockIdAsync(gradeBlockId);
                    return Ok(classesByGrade);
                }
                var allRooms = await _schoolService.GetClassRoomsAsync();
                return Ok(allRooms);
            }

            // 2. Nếu là Teacher, tìm lớp của mình
            if (User.IsInRole("Teacher"))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var teacher = await _userService.GetTeacherByUserIdAsync(userId!);

                if (teacher == null) return Ok(new List<ClassRoom>()); // Không tìm thấy hồ sơ GV

                // Cần thêm hàm này trong ISchoolService (hoặc lọc thủ công tạm thời)
                // Tạm thời lọc thủ công từ danh sách tất cả (không tối ưu nhưng chạy được ngay)
                var allRooms = await _schoolService.GetClassRoomsAsync();
                var myRooms = allRooms.Where(c => c.HomeroomTeacherId == teacher.Id).ToList();

                return Ok(myRooms);
            }

            return Forbid();
        }

        /// <summary>
        /// Gets a single classroom by its ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetClassRoomById(string id)
        {
            var classRoom = await _schoolService.GetClassRoomByIdAsync(id);
            if (classRoom == null) return NotFound();

            // TODO: Nếu là Teacher, nên kiểm tra xem lớp này có thuộc về mình không

            return Ok(classRoom);
        }

        /// <summary>
        /// Creates a new classroom. (Admin & Teacher)
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin, Teacher")] // Mở quyền cho Teacher
        public async Task<IActionResult> CreateClassRoom([FromBody] CreateClassRoomDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // --- Validation ---
            // 1. GradeBlock (Chỉ check nếu có gửi lên)
            if (!string.IsNullOrEmpty(dto.GradeBlockId))
            {
                var gradeBlock = await _schoolService.GetGradeBlockByIdAsync(dto.GradeBlockId);
                if (gradeBlock == null)
                {
                    return BadRequest(new { message = $"GradeBlockId '{dto.GradeBlockId}' does not exist." });
                }
            }

            // 2. Check duplicate name
            var existingName = await _schoolService.GetClassRoomByNameAsync(dto.Name);
            if (existingName != null)
            {
                return BadRequest(new { message = $"ClassRoom Name '{dto.Name}' already exists." });
            }

            // --- Create ---
            // Gọi service tạo lớp (lưu ý: Service hiện tại chưa hỗ trợ gán GV ngay lúc tạo)
            // Nên ta sẽ tạo xong rồi update lại HomeroomTeacherId nếu người tạo là Teacher.

            var newClassRoom = await _schoolService.CreateClassRoomAsync(dto);

            // --- Auto Assign Teacher (Nếu người tạo là Teacher) ---
            if (User.IsInRole("Teacher"))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var teacher = await _userService.GetTeacherByUserIdAsync(userId!);

                if (teacher != null)
                {
                    // Gán luôn GV này làm chủ nhiệm lớp vừa tạo
                    await _schoolService.AssignHomeroomTeacherAsync(newClassRoom.Id, teacher.Id);

                    // Cập nhật lại object trả về để Frontend thấy ngay
                    newClassRoom.HomeroomTeacherId = teacher.Id;
                }
            }

            return CreatedAtAction(nameof(GetClassRoomById), new { id = newClassRoom.Id }, newClassRoom);
        }

        /// <summary>
        /// Updates an existing classroom's name.
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin, Teacher")]
        public async Task<IActionResult> UpdateClassRoom(string id, [FromBody] UpdateClassRoomDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var classRoom = await _schoolService.GetClassRoomByIdAsync(id);
            if (classRoom == null) return NotFound(new { message = "ClassRoom not found." });

            // Nếu là Teacher, phải check xem lớp này có phải của mình không
            if (User.IsInRole("Teacher"))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var teacher = await _userService.GetTeacherByUserIdAsync(userId!);
                if (teacher == null || classRoom.HomeroomTeacherId != teacher.Id)
                {
                    return Forbid("You are not allowed to update this class.");
                }
            }

            // Check duplicate name
            var existingName = await _schoolService.GetClassRoomByNameAsync(dto.Name);
            if (existingName != null && existingName.Id != id)
            {
                return BadRequest(new { message = $"ClassRoom Name '{dto.Name}' already exists." });
            }

            var success = await _schoolService.UpdateClassRoomAsync(id, dto);
            if (!success) return BadRequest(new { message = "Failed to update classroom." });

            return NoContent();
        }

        /// <summary>
        /// Deletes a classroom by its ID (And all students inside it).
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin, Teacher")]
        public async Task<IActionResult> DeleteClassRoom(string id)
        {
            // 1. Kiểm tra lớp tồn tại
            var classRoom = await _schoolService.GetClassRoomByIdAsync(id);
            if (classRoom == null) return NotFound(new { message = "ClassRoom not found." });

            // 2. Nếu là Teacher, kiểm tra quyền sở hữu
            if (User.IsInRole("Teacher"))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var teacher = await _userService.GetTeacherByUserIdAsync(userId!);
                if (teacher == null || classRoom.HomeroomTeacherId != teacher.Id)
                {
                    return Forbid("You are not allowed to delete this class.");
                }
            }

            // --- LOGIC MỚI: XÓA HỌC SINH TRƯỚC ---
            // Lấy danh sách học sinh của lớp này
            var studentsInClass = await _userService.GetStudentsAsync(id);

            // Duyệt và xóa từng học sinh (Xóa cả Profile và User phụ huynh)
            foreach (var student in studentsInClass)
            {
                await _userService.DeleteStudentAsync(student.Id);
            }
            // --------------------------------------

            // 3. Xóa lớp học
            var success = await _schoolService.DeleteClassRoomAsync(id);
            if (!success) return BadRequest(new { message = "Failed to delete classroom." });

            return NoContent();
        }
        #endregion
    }
}