#region Usings
using MongoDB.Driver;
using TeacherHub.Api.Dtos;
using TeacherHub.Api.Models;
#endregion

namespace TeacherHub.Api.Services
{
    // --- 1. INTERFACE ---
    public interface IStatisticsService
    {
        Task<DashboardDto?> GetDashboardAsync(string userId);
        Task<ClassDashboardDto> GetClassDashboardAsync(string classId);
    }

    // --- 2. IMPLEMENTATION ---
    public class StatisticsService : IStatisticsService
    {
        private readonly IMongoCollection<Student> _students;
        private readonly IMongoCollection<ClassRoom> _classRooms;
        private readonly IMongoCollection<WorkSchedule> _workSchedules;
        private readonly IMongoCollection<ScoreEntry> _scores;
        private readonly IUserService _userService;

        public StatisticsService(IMongoDatabase db, IUserService userService)
        {
            _students = db.GetCollection<Student>("Students");
            _classRooms = db.GetCollection<ClassRoom>("ClassRooms");
            _workSchedules = db.GetCollection<WorkSchedule>("WorkSchedules");

            // LƯU Ý: Tên collection này phải khớp 100% với bên ScoreService.cs
            // Nếu bên kia là "Scores", hãy đổi dòng dưới thành "Scores"
            _scores = db.GetCollection<ScoreEntry>("ScoreEntries");

            _userService = userService;
        }

        // ---------------- A. Dashboard Tổng quan ----------------
        public async Task<DashboardDto?> GetDashboardAsync(string userId)
        {
            // 1. Lấy thông tin giáo viên từ UserID
            var teacher = await _userService.GetTeacherByUserIdAsync(userId);
            if (teacher == null) return null;

            // 2. Lấy danh sách lớp của giáo viên này
            var myClasses = await _classRooms.Find(c => c.HomeroomTeacherId == teacher.Id).ToListAsync();
            var myClassIds = myClasses.Select(c => c.Id).ToList();

            // 3. Đếm tổng học sinh
            var totalStudents = await _students.CountDocumentsAsync(s => myClassIds.Contains(s.ClassRoomId));

            // 4. Đếm lịch dạy trong tháng này
            var startOfMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
            var endOfMonth = startOfMonth.AddMonths(1);

            var scheduleFilter =
                Builders<WorkSchedule>.Filter.ElemMatch(s => s.Targets,
                    t => t.Type == "ClassRoom" && myClassIds.Contains(t.TargetId))
                & Builders<WorkSchedule>.Filter.Gte(s => s.StartTime, startOfMonth)
                & Builders<WorkSchedule>.Filter.Lt(s => s.StartTime, endOfMonth);

            var totalSchedulesMonth = await _workSchedules.CountDocumentsAsync(scheduleFilter);


            // 5. Lấy lịch dạy HÔM NAY
            var nowUtc = DateTime.UtcNow;
            var todayInVn = nowUtc.AddHours(7).Date;
            var todayStart = todayInVn.AddHours(-7);
            var todayEnd = todayStart.AddDays(1);

            var todayFilter =
                Builders<WorkSchedule>.Filter.ElemMatch(s => s.Targets,
                    t => t.Type == "ClassRoom" && myClassIds.Contains(t.TargetId))
                & Builders<WorkSchedule>.Filter.Gte(s => s.StartTime, todayStart)
                & Builders<WorkSchedule>.Filter.Lt(s => s.StartTime, todayEnd);

            var todaySchedulesRaw = await _workSchedules
                .Find(todayFilter)
                .SortBy(s => s.StartTime)
                .ToListAsync();

            // Map sang DTO đơn giản
            var todaySchedules = todaySchedulesRaw.Select(s =>
            {
                var classId = s.Targets.FirstOrDefault(t => t.Type == "ClassRoom")?.TargetId;
                var className = myClasses.FirstOrDefault(c => c.Id == classId)?.Name ?? "Lớp ?";
                return new WorkScheduleDto
                {
                    Id = s.Id,
                    Title = s.Title,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime,
                    ClassName = className
                };
            }).ToList();

            // 6. Thống kê sĩ số từng lớp (cho biểu đồ)
            var classStats = new List<ClassStatDto>();
            foreach (var cls in myClasses)
            {
                var count = await _students.CountDocumentsAsync(s => s.ClassRoomId == cls.Id);
                classStats.Add(new ClassStatDto
                {
                    ClassName = cls.Name,
                    StudentCount = (int)count
                });
            }

            return new DashboardDto
            {
                TotalClasses = myClasses.Count,
                TotalStudents = (int)totalStudents,
                TotalSchedulesThisMonth = (int)totalSchedulesMonth,
                TodaySchedules = todaySchedules,
                ClassStats = classStats
            };
        }

        // ---------------- B. Dashboard Chi tiết Lớp ----------------
        public async Task<ClassDashboardDto> GetClassDashboardAsync(string classId)
        {
            // 1. Thống kê Lịch dạy của lớp
            var scheduleFilter = Builders<WorkSchedule>.Filter.ElemMatch(
                s => s.Targets,
                t => t.Type == "ClassRoom" && t.TargetId == classId
            );

            var schedules = await _workSchedules.Find(scheduleFilter).ToListAsync();

            var totalScheduled = schedules.Count(s => s.Status == "Scheduled");
            var totalCompleted = schedules.Count(s => s.Status == "Completed");
            var totalCanceled = schedules.Count(s => s.Status == "Canceled");

            // 2. Thống kê Học sinh (Điểm, Chuyên cần)
            var students = await _students.Find(s => s.ClassRoomId == classId).ToListAsync();
            var studentStats = new List<StudentStatDto>();

            // Lấy danh sách các buổi đã dạy xong để tính chuyên cần
            var completedSchedules = schedules.Where(x => x.Status == "Completed").ToList();

            foreach (var st in students)
            {
                // --- TÍNH ĐIỂM ---
                // Tìm điểm của học sinh này
                var scores = await _scores.Find(x => x.StudentId == st.Id).ToListAsync();

                // Lọc ra các điểm số thực (bỏ qua null)
                var numericScores = scores
                    .Where(x => x.ScoreValue.HasValue)
                    .Select(x => x.ScoreValue!.Value)
                    .ToList();

                var avgScore = numericScores.Any() ? Math.Round(numericScores.Average(), 1) : 0;

                // Đếm số bản ghi (bao gồm cả điểm và nhận xét)
                var scoreCount = scores.Count;

                // Đếm riêng nhận xét có nội dung
                var commentCount = scores.Count(x => !string.IsNullOrWhiteSpace(x.Comment));


                // --- TÍNH CHUYÊN CẦN ---
                int attended = 0;
                int absent = 0;

                foreach (var sch in completedSchedules)
                {
                    // Tìm record điểm danh của em này trong buổi học
                    // (Nếu WorkSchedule.Attendance là null thì coi như chưa điểm danh)
                    var record = sch.Attendance?.FirstOrDefault(a => a.StudentId == st.Id);


                    if (record != null)
                    {
                        if (record.IsPresent) attended++;
                        else absent++;
                    }
                    else
                    {
                        attended++;
                    }
                }

                studentStats.Add(new StudentStatDto
                {
                    Id = st.Id,
                    FullName = st.FullName,
                    StudentCode = st.StudentCode ?? "---",
                    AvgScore = avgScore,
                    ScoreCount = scoreCount,    // Tổng số bài (khớp với Frontend)
                    CommentCount = commentCount,
                    AttendedCount = attended,
                    AbsentCount = absent
                });
            }

            return new ClassDashboardDto
            {
                TotalScheduled = totalScheduled,
                TotalCompleted = totalCompleted,
                TotalCanceled = totalCanceled,
                Students = studentStats
            };
        }
    }
}