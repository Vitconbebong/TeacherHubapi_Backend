#region Usings
using MongoDB.Driver;
using TeacherHub.Api.Dtos;
using TeacherHub.Api.Models;
#endregion

namespace TeacherHub.Api.Services
{
    public class CommunicationService : ICommunicationService
    {
        #region Fields

        private readonly IMongoCollection<Announcement> _announcementsCollection;
        private readonly IMongoCollection<WorkSchedule> _workSchedulesCollection;
        private readonly IMongoCollection<ChatMessage> _chatMessagesCollection;
        private readonly IMongoCollection<Student> _studentsCollection;
        private readonly IMongoCollection<Teacher> _teachersCollection;
        private readonly IMongoCollection<ClassRoom> _classRoomsCollection;
        private readonly ISchoolService _schoolService;
        private readonly IUserService _userService;

        #endregion

        #region Constructor

        public CommunicationService(IMongoDatabase database, ISchoolService schoolService, IUserService userService)
        {
            _announcementsCollection = database.GetCollection<Announcement>("Announcements");
            _workSchedulesCollection = database.GetCollection<WorkSchedule>("WorkSchedules");
            _chatMessagesCollection = database.GetCollection<ChatMessage>("ChatMessages");
            _studentsCollection = database.GetCollection<Student>("Students");
            _teachersCollection = database.GetCollection<Teacher>("Teachers");
            _classRoomsCollection = database.GetCollection<ClassRoom>("ClassRooms");
            _schoolService = schoolService;
            _userService = userService;
        }

        #endregion

        #region Public Methods (Announcements)

        public async Task<(bool IsSuccess, object Data)> CreateAnnouncementAsync(CreateAnnouncementDto dto, string authorId)
        {
            if (dto.Scope != "Global" && string.IsNullOrEmpty(dto.TargetId))
            {
                return (false, "TargetId is required for non-Global scopes.");
            }
            if (dto.Scope == "ClassRoom")
            {
                if (await _schoolService.GetClassRoomByIdAsync(dto.TargetId!) == null)
                    return (false, "Invalid ClassRoomId.");
            }
            else if (dto.Scope == "TeacherGroup")
            {
                if (await _schoolService.GetTeacherGroupByIdAsync(dto.TargetId!) == null)
                    return (false, "Invalid TeacherGroupId.");
            }
            var newAnnouncement = new Announcement
            {
                Title = dto.Title,
                Content = dto.Content,
                CreatedAt = DateTime.UtcNow,
                AuthorId = authorId,
                Scope = dto.Scope,
                TargetId = dto.TargetId
            };
            await _announcementsCollection.InsertOneAsync(newAnnouncement);
            return (true, newAnnouncement);
        }

        public async Task<List<Announcement>> GetAllAnnouncementsAsync()
        {
            return await _announcementsCollection.Find(_ => true)
                .SortByDescending(a => a.CreatedAt).ToListAsync();
        }

        public async Task<List<Announcement>> GetMyAnnouncementsAsync(string userRole, string userId)
        {
            // 1. Lọc thông báo toàn trường (Global)
            var globalFilter = Builders<Announcement>.Filter.Eq(a => a.Scope, "Global");
            var targetIds = new List<string?>();

            if (userRole == "Student")
            {
                var studentProfile = await _studentsCollection.Find(s => s.UserId == userId).FirstOrDefaultAsync();
                if (studentProfile != null)
                {
                    targetIds.Add(studentProfile.ClassRoomId);
                }
            }
            else if (userRole == "Teacher")
            {
                var teacherProfile = await _teachersCollection.Find(t => t.UserId == userId).FirstOrDefaultAsync();
                if (teacherProfile != null)
                {
                    targetIds.Add(teacherProfile.TeacherGroupId);

                    // --- SỬA LOGIC TẠI ĐÂY ---
                    // Thay vì FirstOrDefault (chỉ lấy 1 lớp), ta lấy TOÀN BỘ lớp giáo viên dạy
                    var myClasses = await _classRoomsCollection.Find(c => c.HomeroomTeacherId == teacherProfile.Id).ToListAsync();
                    foreach (var cls in myClasses)
                    {
                        targetIds.Add(cls.Id); // Thêm ID của tất cả các lớp vào danh sách cần lấy tin
                    }
                    // -------------------------
                }
            }

            // 2. Lọc thông báo theo danh sách TargetId (Lớp/Tổ)
            var specificFilter = Builders<Announcement>.Filter.In(a => a.TargetId, targetIds);

            // 3. Lọc thông báo do CHÍNH MÌNH tạo (để giáo viên thấy bài mình vừa đăng)
            var authorFilter = Builders<Announcement>.Filter.Eq(a => a.AuthorId, userId);

            // Kết hợp tất cả: (Global) HOẶC (Thuộc lớp/tổ mình) HOẶC (Do mình viết)
            var combinedFilter = Builders<Announcement>.Filter.Or(globalFilter, specificFilter, authorFilter);

            return await _announcementsCollection.Find(combinedFilter)
                .SortByDescending(a => a.CreatedAt).ToListAsync();
        }

        public async Task<Announcement?> GetAnnouncementByIdAsync(string id)
        {
            return await _announcementsCollection.Find(a => a.Id == id).FirstOrDefaultAsync();
        }

        public async Task<bool> DeleteAnnouncementAsync(string id)
        {
            var deleteResult = await _announcementsCollection.DeleteOneAsync(a => a.Id == id);
            return deleteResult.IsAcknowledged && deleteResult.DeletedCount > 0;
        }

        #endregion

        #region WorkSchedule Methods    

        public async Task<(bool IsSuccess, object Data)> CreateWorkScheduleAsync(CreateWorkScheduleDto dto, string authorId)
        {
            var scheduleTargets = new List<ScheduleTarget>();
            foreach (var targetDto in dto.Targets)
            {
                if (targetDto.Type == "TeacherGroup")
                {
                    if (await _schoolService.GetTeacherGroupByIdAsync(targetDto.TargetId) == null)
                        return (false, $"Invalid TeacherGroupId: {targetDto.TargetId}");
                }
                else if (targetDto.Type == "Teacher")
                {
                    if (await _userService.GetTeacherByIdAsync(targetDto.TargetId) == null)
                        return (false, $"Invalid TeacherId: {targetDto.TargetId}");
                }
                else if (targetDto.Type == "ClassRoom")
                {
                    if (await _schoolService.GetClassRoomByIdAsync(targetDto.TargetId) == null)
                        return (false, $"Invalid ClassRoomId: {targetDto.TargetId}");
                }
                scheduleTargets.Add(new ScheduleTarget { Type = targetDto.Type, TargetId = targetDto.TargetId });
            }
            var newSchedule = new WorkSchedule
            {
                Title = dto.Title,
                Content = dto.Content,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                AuthorId = authorId,
                Targets = scheduleTargets,
                IsRecurring = dto.IsRecurring, // <--- QUAN TRỌNG: Lưu trạng thái lặp lại
                Status = "Scheduled",
                CreatedAt = DateTime.UtcNow
            };
            await _workSchedulesCollection.InsertOneAsync(newSchedule);
            return (true, newSchedule);
        }

        public async Task<List<WorkSchedule>> GetAllWorkSchedulesAsync()
        {
            return await _workSchedulesCollection.Find(_ => true)
                .SortByDescending(s => s.StartTime).ToListAsync();
        }

        // Hàm lấy lịch (Đã bao gồm logic tìm theo lớp học thêm)
        public async Task<List<WorkSchedule>> GetMyWorkSchedulesAsync(string userId)
        {
            // --- LOGIC CHO GIÁO VIÊN ---
            var teacherProfile = await _teachersCollection.Find(t => t.UserId == userId).FirstOrDefaultAsync();
            if (teacherProfile != null)
            {
                // ... (Logic giáo viên giữ nguyên) ...
                var directFilter = Builders<WorkSchedule>.Filter.ElemMatch(
                    s => s.Targets,
                    t => t.Type == "Teacher" && t.TargetId == teacherProfile.Id
                );

                var groupFilter = Builders<WorkSchedule>.Filter.ElemMatch(
                    s => s.Targets,
                    t => t.Type == "TeacherGroup" && t.TargetId == teacherProfile.TeacherGroupId
                );

                var myClassRooms = await _classRoomsCollection.Find(c => c.HomeroomTeacherId == teacherProfile.Id).ToListAsync();
                var myClassIds = myClassRooms.Select(c => c.Id).ToList();

                var classFilter = Builders<WorkSchedule>.Filter.ElemMatch(
                    s => s.Targets,
                    t => t.Type == "ClassRoom" && myClassIds.Contains(t.TargetId)
                );

                var combinedTeacherFilter = Builders<WorkSchedule>.Filter.Or(directFilter, groupFilter, classFilter);
                return await _workSchedulesCollection.Find(combinedTeacherFilter)
                    .SortByDescending(s => s.StartTime).ToListAsync();
            }

            // --- LOGIC CHO HỌC SINH (PHỤ HUYNH) ---
            // Tìm hồ sơ học sinh dựa trên UserID của phụ huynh
            // Lưu ý: Một phụ huynh có thể có nhiều con (nhiều hồ sơ student).
            // Logic này hiện tại chỉ lấy hồ sơ đầu tiên tìm thấy.
            var studentProfile = await _studentsCollection.Find(s => s.UserId == userId).FirstOrDefaultAsync();

            if (studentProfile != null)
            {
                // Lịch được gán cho Lớp của học sinh
                var classRoomFilter = Builders<WorkSchedule>.Filter.ElemMatch(
                    s => s.Targets,
                    t => (t.Type == "ClassRoom" || t.Type == "Classroom") && t.TargetId == studentProfile.ClassRoomId
                );

                // (Tùy chọn) Lịch gán trực tiếp cho Học sinh (nếu có tính năng này sau này)
                // var directStudentFilter = ...

                return await _workSchedulesCollection.Find(classRoomFilter)
                    .SortByDescending(s => s.StartTime).ToListAsync();
            }

            // Nếu không tìm thấy hồ sơ nào
            return new List<WorkSchedule>();
        }

        public async Task<WorkSchedule?> GetWorkScheduleByIdAsync(string id)
        {
            return await _workSchedulesCollection.Find(s => s.Id == id).FirstOrDefaultAsync();
        }

        public async Task<bool> DeleteWorkScheduleAsync(string id)
        {
            var deleteResult = await _workSchedulesCollection.DeleteOneAsync(s => s.Id == id);
            return deleteResult.IsAcknowledged && deleteResult.DeletedCount > 0;
        }

        // --- HÀM MỚI: Cập nhật trạng thái & Tự động lặp lịch ---
        public async Task<bool> UpdateScheduleStatusAsync(string id, string newStatus, string? cancelReason)
        {
            var schedule = await _workSchedulesCollection.Find(s => s.Id == id).FirstOrDefaultAsync();
            if (schedule == null) return false;

            var updateDef = Builders<WorkSchedule>.Update
                .Set(s => s.Status, newStatus)
                .Set(s => s.CancelReason, cancelReason);

            await _workSchedulesCollection.UpdateOneAsync(s => s.Id == id, updateDef);

            // Logic tự động tạo lịch tuần sau
            if (newStatus == "Completed" && schedule.IsRecurring)
            {
                var nextSchedule = new WorkSchedule
                {
                    Title = schedule.Title,
                    Content = schedule.Content,
                    // Cộng thêm 7 ngày
                    StartTime = schedule.StartTime.AddDays(7),
                    EndTime = schedule.EndTime.AddDays(7),
                    AuthorId = schedule.AuthorId,
                    Targets = schedule.Targets,
                    IsRecurring = true, // Lịch mới vẫn tiếp tục lặp
                    Status = "Scheduled",
                    CreatedAt = DateTime.UtcNow
                };
                await _workSchedulesCollection.InsertOneAsync(nextSchedule);
            }

            return true;
        }

        public async Task<bool> UpdateWorkScheduleAsync(string id, UpdateWorkScheduleDto dto)
        {
            var updateDef = Builders<WorkSchedule>.Update.Combine(); // Khởi tạo bộ update rỗng

            if (!string.IsNullOrEmpty(dto.Title)) updateDef = updateDef.Set(s => s.Title, dto.Title);
            if (!string.IsNullOrEmpty(dto.Content)) updateDef = updateDef.Set(s => s.Content, dto.Content);
            if (dto.StartTime.HasValue) updateDef = updateDef.Set(s => s.StartTime, dto.StartTime);
            if (dto.EndTime.HasValue) updateDef = updateDef.Set(s => s.EndTime, dto.EndTime);

            // Luôn cập nhật ngày sửa
            // updateDef = updateDef.Set(s => s.UpdatedAt, DateTime.UtcNow); // Nếu model có trường này

            var result = await _workSchedulesCollection.UpdateOneAsync(s => s.Id == id, updateDef);
            return result.ModifiedCount > 0;
        }

        #endregion

        #region Chat Methods

        public async Task<ChatMessage> SaveMessageAsync(string senderId, string receiverId, string content, string type = "Text", string? fileUrl = null)
        {
            var newMessage = new ChatMessage
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                Content = content,
                Type = type,       // <--- Mới
                FileUrl = fileUrl, // <--- Mới
                SentAt = DateTime.UtcNow,
                IsRead = false
            };
            await _chatMessagesCollection.InsertOneAsync(newMessage);
            return newMessage;
        }

        // THÊM HÀM MỚI: Sửa tin nhắn
        public async Task<ChatMessage?> EditMessageAsync(string messageId, string userId, string newContent)
        {
            var msg = await _chatMessagesCollection.Find(m => m.Id == messageId).FirstOrDefaultAsync();
            if (msg == null || msg.SenderId != userId || msg.IsDeleted) return null; // Chỉ chủ nhân mới được sửa và chưa xóa

            var updateDef = Builders<ChatMessage>.Update
                .Set(m => m.Content, newContent)
                .Set(m => m.IsEdited, true)
                .Push(m => m.EditHistory, msg.Content); // Lưu nội dung cũ vào lịch sử

            await _chatMessagesCollection.UpdateOneAsync(m => m.Id == messageId, updateDef);

            // Trả về message mới nhất để SignalR gửi đi
            return await _chatMessagesCollection.Find(m => m.Id == messageId).FirstOrDefaultAsync();
        }

        // THÊM HÀM MỚI: Xóa tin nhắn (Soft Delete)
        public async Task<ChatMessage?> DeleteMessageAsync(string messageId, string userId)
        {
            var msg = await _chatMessagesCollection.Find(m => m.Id == messageId).FirstOrDefaultAsync();
            if (msg == null || msg.SenderId != userId) return null;

            var updateDef = Builders<ChatMessage>.Update
                .Set(m => m.IsDeleted, true)
                .Set(m => m.Content, "Tin nhắn đã bị thu hồi"); // Hoặc giữ nguyên nếu muốn Admin xem

            await _chatMessagesCollection.UpdateOneAsync(m => m.Id == messageId, updateDef);

            return await _chatMessagesCollection.Find(m => m.Id == messageId).FirstOrDefaultAsync();
        }

        public async Task<List<ChatMessage>> GetMessageHistoryAsync(string userOneId, string userTwoId)
        {
            var filter = Builders<ChatMessage>.Filter.Or(
                Builders<ChatMessage>.Filter.Eq(m => m.SenderId, userOneId) & Builders<ChatMessage>.Filter.Eq(m => m.ReceiverId, userTwoId),
                Builders<ChatMessage>.Filter.Eq(m => m.SenderId, userTwoId) & Builders<ChatMessage>.Filter.Eq(m => m.ReceiverId, userOneId)
            );
            return await _chatMessagesCollection.Find(filter)
                .SortBy(m => m.SentAt)
                .ToListAsync();
        }

        public async Task<bool> SaveAttendanceAsync(string id, UpdateAttendanceDto dto)
        {
            var schedule = await _workSchedulesCollection.Find(s => s.Id == id).FirstOrDefaultAsync();
            if (schedule == null) return false;

            // Map DTO sang Model
            var records = dto.Attendance.Select(a => new AttendanceRecord
            {
                StudentId = a.StudentId,
                IsPresent = a.IsPresent,
                Note = a.Note
            }).ToList();

            var updateDef = Builders<WorkSchedule>.Update
                .Set(s => s.LessonLog, dto.LessonLog)
                .Set(s => s.Attendance, records)
                .Set(s => s.Status, "Completed"); // Đánh dấu đã hoàn thành

            await _workSchedulesCollection.UpdateOneAsync(s => s.Id == id, updateDef);

            if (schedule.IsRecurring && schedule.Status != "Completed")
            {
                var nextSchedule = new WorkSchedule
                {
                    Title = schedule.Title,
                    Content = schedule.Content,
                    // Cộng thêm 7 ngày
                    StartTime = schedule.StartTime.AddDays(7),
                    EndTime = schedule.EndTime.AddDays(7),
                    AuthorId = schedule.AuthorId,
                    Targets = schedule.Targets,
                    IsRecurring = true, // Lịch mới vẫn tiếp tục lặp
                    Status = "Scheduled",
                    CreatedAt = DateTime.UtcNow
                };
                await _workSchedulesCollection.InsertOneAsync(nextSchedule);
            }
            // ----------------------------------------------------------

            return true;
        }

        public async Task<bool> UpdateAnnouncementAsync(string id, string title, string content)
        {
            var update = Builders<Announcement>.Update
                .Set(a => a.Title, title)
                .Set(a => a.Content, content);

            var result = await _announcementsCollection.UpdateOneAsync(a => a.Id == id, update);
            return result.ModifiedCount > 0;
        }

        #endregion
    }
}