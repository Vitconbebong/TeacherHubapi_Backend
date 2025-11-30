#region Usings
using MongoDB.Driver;
using TeacherHub.Api.Dtos;
using TeacherHub.Api.Models;
#endregion

namespace TeacherHub.Api.Services
{
    public class UserService : IUserService
    {
        #region Fields

        private readonly IMongoCollection<User> _usersCollection;
        private readonly IMongoCollection<Teacher> _teachersCollection;
        private readonly IMongoCollection<Student> _studentsCollection;
        private readonly ISchoolService _schoolService;

        #endregion

        #region Constructor

        public UserService(IMongoDatabase database, ISchoolService schoolService)
        {
            _usersCollection = database.GetCollection<User>("Users");
            _teachersCollection = database.GetCollection<Teacher>("Teachers");
            _studentsCollection = database.GetCollection<Student>("Students");
            _schoolService = schoolService;
        }

        #endregion

        // ==================================================================
        // =================== TEACHER METHODS ==============================
        // ==================================================================

        #region Teacher Methods


        public async Task<User?> GetUserByIdAsync(string id)
        {
            // Tìm User trong collection Users theo Id
            return await _usersCollection.Find(u => u.Id == id).FirstOrDefaultAsync();
        }

        public async Task<Student?> GetStudentByUserIdAsync(string userId)
        {
            // Tìm Student Profile mà có UserId khớp với tài khoản này
            return await _studentsCollection.Find(s => s.UserId == userId).FirstOrDefaultAsync();
        }
        public async Task<(bool IsSuccess, object Data)> CreateTeacherAsync(CreateTeacherDto dto)
        {
            // --- Step 1: Validate external IDs ---
            if (await _schoolService.GetTeacherGroupByIdAsync(dto.TeacherGroupId) == null)
            {
                return (false, "Invalid TeacherGroupId.");
            }

            // --- Step 2: Create the User account ---
            var existingUser = await _usersCollection.Find(u => u.Username == dto.Username).FirstOrDefaultAsync();
            if (existingUser != null)
            {
                return (false, "Username already exists.");
            }

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            var newUser = new User
            {
                Username = dto.Username,
                PasswordHash = passwordHash,
                FullName = dto.FullName,
                Email = dto.Email,
                Role = "Teacher", // Hard-coded role
                CreatedAt = DateTime.UtcNow
            };
            await _usersCollection.InsertOneAsync(newUser);

            // --- Step 3: Create the Teacher profile ---
            var newTeacherProfile = new Teacher
            {
                UserId = newUser.Id,
                TeacherGroupId = dto.TeacherGroupId,
                SubjectIds = dto.SubjectIds,
                Phone = dto.Phone
            };
            await _teachersCollection.InsertOneAsync(newTeacherProfile);

            // --- Step 4: Return a full DTO ---
            var resultDto = new TeacherDto
            {
                Id = newTeacherProfile.Id,
                TeacherGroupId = newTeacherProfile.TeacherGroupId,
                SubjectIds = newTeacherProfile.SubjectIds,
                Phone = newTeacherProfile.Phone,
                UserId = newUser.Id,
                Username = newUser.Username,
                FullName = newUser.FullName,
                Email = newUser.Email,
                CreatedAt = newUser.CreatedAt
            };

            return (true, resultDto);
        }

        public async Task<List<TeacherDto>> GetTeachersAsync()
        {
            var teachers = await _teachersCollection.Find(_ => true).ToListAsync();
            var userIds = teachers.Select(t => t.UserId).ToList();

            var users = await _usersCollection.Find(u => userIds.Contains(u.Id)).ToListAsync();
            var userMap = users.ToDictionary(u => u.Id);

            var result = teachers.Select(t => new TeacherDto
            {
                Id = t.Id,
                TeacherGroupId = t.TeacherGroupId,
                SubjectIds = t.SubjectIds,
                Phone = t.Phone,
                UserId = t.UserId,
                Username = userMap.ContainsKey(t.UserId) ? userMap[t.UserId].Username : "N/A",
                FullName = userMap.ContainsKey(t.UserId) ? userMap[t.UserId].FullName : "N/A",
                Email = userMap.ContainsKey(t.UserId) ? userMap[t.UserId].Email : "N/A",
                CreatedAt = userMap.ContainsKey(t.UserId) ? userMap[t.UserId].CreatedAt : DateTime.MinValue,
            }).ToList();

            return result;
        }

        public async Task<TeacherDto?> GetTeacherByIdAsync(string id)
        {
            // 'id' is the Teacher Profile ID
            var teacher = await _teachersCollection.Find(t => t.Id == id).FirstOrDefaultAsync();
            if (teacher == null) return null;

            var user = await _usersCollection.Find(u => u.Id == teacher.UserId).FirstOrDefaultAsync();
            if (user == null) return null;

            return new TeacherDto
            {
                Id = teacher.Id,
                TeacherGroupId = teacher.TeacherGroupId,
                SubjectIds = teacher.SubjectIds,
                Phone = teacher.Phone,
                UserId = user.Id,
                Username = user.Username,
                FullName = user.FullName,
                Email = user.Email,
                CreatedAt = user.CreatedAt,
            };
        }

        public async Task<(bool IsSuccess, string Message)> UpdateTeacherAsync(string id, UpdateTeacherDto dto)
        {
            // 'id' is the Teacher Profile ID
            var teacher = await _teachersCollection.Find(t => t.Id == id).FirstOrDefaultAsync();
            if (teacher == null)
            {
                return (false, "Teacher profile not found.");
            }

            // --- Step 1: Update Teacher Profile ---
            var profileUpdate = Builders<Teacher>.Update
                .Set(t => t.TeacherGroupId, dto.TeacherGroupId)
                .Set(t => t.SubjectIds, dto.SubjectIds)
                .Set(t => t.Phone, dto.Phone);
            await _teachersCollection.UpdateOneAsync(t => t.Id == id, profileUpdate);

            // --- Step 2: Update User Account ---
            var userUpdate = Builders<User>.Update
                .Set(u => u.FullName, dto.FullName)
                .Set(u => u.Email, dto.Email);
            await _usersCollection.UpdateOneAsync(u => u.Id == teacher.UserId, userUpdate);

            return (true, "Update successful.");
        }

        public async Task<(bool IsSuccess, string Message)> DeleteTeacherAsync(string id)
        {
            // 'id' is the Teacher Profile ID
            var teacher = await _teachersCollection.Find(t => t.Id == id).FirstOrDefaultAsync();
            if (teacher == null)
            {
                return (false, "Teacher profile not found.");
            }

            // --- Step 1: Delete Teacher Profile ---
            await _teachersCollection.DeleteOneAsync(t => t.Id == id);

            // --- Step 2: Delete User Account ---
            await _usersCollection.DeleteOneAsync(u => u.Id == teacher.UserId);

            return (true, "Delete successful.");
        }

        /// <summary>
        /// (HÀM MỚI CHO TKB)
        /// Gets a teacher profile DTO by their User account ID.
        /// </summary>
        public async Task<TeacherDto?> GetTeacherByUserIdAsync(string userId)
        {
            // 'userId' is the User Account ID
            var teacher = await _teachersCollection.Find(t => t.UserId == userId).FirstOrDefaultAsync();
            if (teacher == null) return null;

            // Re-use the existing function to avoid repeating code
            return await GetTeacherByIdAsync(teacher.Id);
        }

        #endregion

        // ==================================================================
        // =================== STUDENT METHODS ==============================
        // ==================================================================

        #region Student Methods

        public async Task<(bool IsSuccess, object Data)> CreateStudentAsync(CreateStudentDto dto)
        {
            // --- Step 1: Validate external IDs ---
            if (await _schoolService.GetClassRoomByIdAsync(dto.ClassRoomId) == null)
            {
                return (false, "Invalid ClassRoomId.");
            }

            // --- Step 2: Handle Parent User Account (Check or Create) ---
            var existingUser = await _usersCollection.Find(u => u.Username == dto.ParentUsername).FirstOrDefaultAsync();

            string parentId;
            string parentUsername;
            string parentFullName;
            string? parentEmail;

            if (existingUser != null)
            {
                // TRƯỜNG HỢP 1: TÀI KHOẢN PHỤ HUYNH ĐÃ TỒN TẠI -> SỬ DỤNG LẠI (REUSE)
                // Thay vì báo lỗi, ta lấy ID của phụ huynh cũ để liên kết với học sinh mới.
                parentId = existingUser.Id;
                parentUsername = existingUser.Username;
                parentFullName = existingUser.FullName;
                parentEmail = existingUser.Email;

                // (Tùy chọn: Nếu muốn cập nhật tên/email phụ huynh theo thông tin mới nhất, bạn có thể thêm lệnh UpdateOneAsync ở đây)
            }
            else
            {
                // TRƯỜNG HỢP 2: TÀI KHOẢN MỚI -> TẠO MỚI (CREATE NEW)
                string passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.ParentPassword);
                var newUser = new User
                {
                    Username = dto.ParentUsername,
                    PasswordHash = passwordHash,
                    FullName = dto.ParentFullName,
                    Email = dto.ParentEmail,
                    Role = "Student", // Hoặc "Parent" tùy quy ước
                    CreatedAt = DateTime.UtcNow
                };
                await _usersCollection.InsertOneAsync(newUser);

                parentId = newUser.Id;
                parentUsername = newUser.Username;
                parentFullName = newUser.FullName;
                parentEmail = newUser.Email;
            }

            // --- Step 3: Create the Student profile (LUÔN TẠO MỚI) ---
            // Một phụ huynh (parentId) có thể có nhiều hồ sơ học sinh (ở các lớp khác nhau)
            var newStudentProfile = new Student
            {
                UserId = parentId, // Liên kết với tài khoản phụ huynh (cũ hoặc mới)
                ClassRoomId = dto.ClassRoomId,
                FullName = dto.StudentFullName,
                DateOfBirth = dto.StudentDateOfBirth,
                StudentCode = dto.StudentCode
            };
            await _studentsCollection.InsertOneAsync(newStudentProfile);

            // --- Step 4: Return a full DTO ---
            var resultDto = new StudentDto
            {
                Id = newStudentProfile.Id,
                ClassRoomId = newStudentProfile.ClassRoomId,
                StudentFullName = newStudentProfile.FullName,
                StudentDateOfBirth = newStudentProfile.DateOfBirth,
                StudentCode = newStudentProfile.StudentCode,
                UserId = parentId,
                ParentUsername = parentUsername,
                ParentFullName = parentFullName,
                ParentEmail = parentEmail
            };

            return (true, resultDto);
        }

        public async Task<List<StudentDto>> GetStudentsAsync(string? classRoomId)
        {
            var filter = Builders<Student>.Filter.Empty;
            if (!string.IsNullOrEmpty(classRoomId))
            {
                filter = Builders<Student>.Filter.Eq(s => s.ClassRoomId, classRoomId);
            }

            var students = await _studentsCollection.Find(filter).ToListAsync();
            var userIds = students.Select(s => s.UserId).ToList();

            var users = await _usersCollection.Find(u => userIds.Contains(u.Id)).ToListAsync();
            var userMap = users.ToDictionary(u => u.Id);

            var result = students.Select(s => new StudentDto
            {
                Id = s.Id,
                ClassRoomId = s.ClassRoomId,
                StudentFullName = s.FullName,
                StudentDateOfBirth = s.DateOfBirth,
                StudentCode = s.StudentCode,
                UserId = s.UserId,
                ParentUsername = userMap.ContainsKey(s.UserId) ? userMap[s.UserId].Username : "N/A",
                ParentFullName = userMap.ContainsKey(s.UserId) ? userMap[s.UserId].FullName : "N/A",
                ParentEmail = userMap.ContainsKey(s.UserId) ? userMap[s.UserId].Email : "N/A",
            }).ToList();

            return result;
        }

        public async Task<StudentDto?> GetStudentByIdAsync(string id)
        {
            // 'id' is the Student Profile ID
            var student = await _studentsCollection.Find(s => s.Id == id).FirstOrDefaultAsync();
            if (student == null) return null;

            var user = await _usersCollection.Find(u => u.Id == student.UserId).FirstOrDefaultAsync();
            if (user == null) return null; // Data inconsistency

            return new StudentDto
            {
                Id = student.Id,
                ClassRoomId = student.ClassRoomId,
                StudentFullName = student.FullName,
                StudentDateOfBirth = student.DateOfBirth,
                StudentCode = student.StudentCode,
                UserId = user.Id,
                ParentUsername = user.Username,
                ParentFullName = user.FullName,
                ParentEmail = user.Email,
            };
        }

        public async Task<(bool IsSuccess, string Message)> UpdateStudentAsync(string id, UpdateStudentDto dto)
        {
            // 'id' is the Student Profile ID
            var student = await _studentsCollection.Find(s => s.Id == id).FirstOrDefaultAsync();
            if (student == null)
            {
                return (false, "Student profile not found.");
            }

            // Validate new ClassRoomId
            if (await _schoolService.GetClassRoomByIdAsync(dto.ClassRoomId) == null)
            {
                return (false, "Invalid ClassRoomId.");
            }

            // --- Step 1: Update Student Profile ---
            var profileUpdate = Builders<Student>.Update
                .Set(s => s.FullName, dto.StudentFullName)
                .Set(s => s.DateOfBirth, dto.StudentDateOfBirth)
                .Set(s => s.StudentCode, dto.StudentCode)
                .Set(s => s.ClassRoomId, dto.ClassRoomId);
            await _studentsCollection.UpdateOneAsync(s => s.Id == id, profileUpdate);

            // --- Step 2: Update Parent User Account ---
            var userUpdate = Builders<User>.Update
                .Set(u => u.FullName, dto.ParentFullName)
                .Set(u => u.Email, dto.ParentEmail);
            await _usersCollection.UpdateOneAsync(u => u.Id == student.UserId, userUpdate);

            return (true, "Update successful.");
        }

        public async Task<(bool IsSuccess, string Message)> DeleteStudentAsync(string id)
        {
            // 'id' is the Student Profile ID
            var student = await _studentsCollection.Find(s => s.Id == id).FirstOrDefaultAsync();
            if (student == null)
            {
                return (false, "Student profile not found.");
            }

            // --- Step 1: Delete Student Profile ---
            await _studentsCollection.DeleteOneAsync(s => s.Id == id);

            // --- Step 2: Delete Parent User Account ---
            await _usersCollection.DeleteOneAsync(u => u.Id == student.UserId);

            return (true, "Delete successful.");
        }

        public async Task<bool> ResetPasswordAsync(string userId, string newPassword)
        {
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            var updateDef = Builders<User>.Update.Set(u => u.PasswordHash, passwordHash);

            var result = await _usersCollection.UpdateOneAsync(u => u.Id == userId, updateDef);
            return result.ModifiedCount > 0;
        }

        public async Task<bool> CheckPasswordAsync(string userId, string password)
        {
            var user = await _usersCollection.Find(u => u.Id == userId).FirstOrDefaultAsync();
            if (user == null) return false;
            return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
        }
        #endregion
    }
}