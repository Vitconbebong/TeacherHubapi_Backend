#region Usings
using MongoDB.Driver;
using TeacherHub.Api.Dtos;
using TeacherHub.Api.Models;
#endregion

namespace TeacherHub.Api.Services
{
    /// <summary>
    /// Implements logic for a Teacher managing their own class.
    /// </summary>
    public class MyClassService : IMyClassService
    {
        #region Fields

        private readonly IMongoCollection<Teacher> _teachersCollection;
        private readonly IMongoCollection<ClassRoom> _classRoomsCollection;
        private readonly IUserService _userService; // Dùng để lấy danh sách học sinh

        #endregion

        #region Constructor

        public MyClassService(IMongoDatabase database, IUserService userService)
        {
            _teachersCollection = database.GetCollection<Teacher>("Teachers");
            _classRoomsCollection = database.GetCollection<ClassRoom>("ClassRooms");
            _userService = userService;
        }

        #endregion

        #region Public Methods

        public async Task<ClassRoom?> GetMyHomeroomClassAsync(string teacherUserId)
        {
            // 1. Find the Teacher Profile ID from the User ID
            var teacherProfile = await _teachersCollection.Find(t => t.UserId == teacherUserId).FirstOrDefaultAsync();
            if (teacherProfile == null)
            {
                return null; // This user is not a teacher
            }

            // 2. Find the class where this teacher is the homeroom teacher
            // (teacherProfile.Id is the Teacher Profile ID)
            var classRoom = await _classRoomsCollection.Find(c => c.HomeroomTeacherId == teacherProfile.Id).FirstOrDefaultAsync();

            return classRoom; // Will be null if they are not a homeroom teacher
        }

        public async Task<List<StudentDto>> GetStudentsInMyClassAsync(string classRoomId)
        {
            // 3. Re-use the existing function from UserService
            // This function already gets all students for a given class ID
            return await _userService.GetStudentsAsync(classRoomId);
        }

        #region CRUD Methods

        public async Task<(bool IsSuccess, object Data)> AddStudentToMyClassAsync(TeacherCreateStudentDto dto, string classRoomId)
        {
            // 1. Map DTO (Chuyển đổi DTO của Teacher -> DTO của Admin/User)
            var createStudentDto = new CreateStudentDto
            {
                ParentUsername = dto.ParentUsername,
                ParentPassword = dto.ParentPassword,
                ParentFullName = dto.ParentFullName,
                ParentEmail = dto.ParentEmail,
                StudentFullName = dto.StudentFullName,
                StudentDateOfBirth = dto.StudentDateOfBirth,
                StudentCode = dto.StudentCode,
                ClassRoomId = classRoomId // <-- Tự động gán ClassRoomId
            };

            // 2. Gọi hàm UserService đã có
            return await _userService.CreateStudentAsync(createStudentDto);
        }

        public async Task<(bool IsSuccess, string Message)> UpdateStudentInMyClassAsync(string studentId, TeacherUpdateStudentDto dto, string classRoomId)
        {
            // 1. Kiểm tra xem học sinh này có đúng là thuộc lớp của GVCN không
            var student = await _userService.GetStudentByIdAsync(studentId);
            if (student == null || student.ClassRoomId != classRoomId)
            {
                return (false, "Student not found in your class.");
            }

            // 2. Map DTO (Chuyển đổi DTO của Teacher -> DTO của Admin/User)
            // Lưu ý: Chúng ta gán ClassRoomId = classRoomId để đảm bảo GV không chuyển lớp
            var updateStudentDto = new UpdateStudentDto
            {
                ParentFullName = dto.ParentFullName,
                ParentEmail = dto.ParentEmail,
                StudentFullName = dto.StudentFullName,
                StudentDateOfBirth = dto.StudentDateOfBirth,
                StudentCode = dto.StudentCode,
                ClassRoomId = classRoomId // <-- Quan trọng: Ngăn GVCN chuyển HS sang lớp khác
            };

            // 3. Gọi hàm UserService đã có
            return await _userService.UpdateStudentAsync(studentId, updateStudentDto);
        }

        public async Task<(bool IsSuccess, string Message)> RemoveStudentFromMyClassAsync(string studentId, string classRoomId)
        {
            // 1. Kiểm tra xem học sinh này có đúng là thuộc lớp của GVCN không
            var student = await _userService.GetStudentByIdAsync(studentId);
            if (student == null || student.ClassRoomId != classRoomId)
            {
                return (false, "Student not found in your class.");
            }

            // 2. Gọi hàm UserService đã có
            return await _userService.DeleteStudentAsync(studentId);
        }

        #endregion

        public async Task<(bool IsSuccess, string Message)> ResetStudentPasswordAsync(string studentId, string classRoomId, string? newPassword)
        {
            // 1. Kiểm tra quyền sở hữu (HS có thuộc lớp này không)
            var student = await _userService.GetStudentByIdAsync(studentId);
            if (student == null || student.ClassRoomId != classRoomId)
            {
                return (false, "Student not found in your class.");
            }

            // 2. Xác định mật khẩu (Mặc định là 123456)
            string passwordToSet = string.IsNullOrEmpty(newPassword) ? "123456" : newPassword;

            // 3. Gọi UserService để đổi pass cho tài khoản phụ huynh (UserId)
            var success = await _userService.ResetPasswordAsync(student.UserId, passwordToSet);

            return success ? (true, "Password reset successfully.") : (false, "Failed to reset password.");
        }
        #endregion


    }
}