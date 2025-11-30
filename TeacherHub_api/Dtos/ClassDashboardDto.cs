namespace TeacherHub.Api.Dtos
{
    public class ClassDashboardDto
    {
        // Thống kê Lịch dạy của lớp này
        public int TotalScheduled { get; set; }
        public int TotalCompleted { get; set; }
        public int TotalCanceled { get; set; }

        // Danh sách học sinh kèm chỉ số
        public List<StudentStatDto> Students { get; set; } = new List<StudentStatDto>();
    }

    public class StudentStatDto
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string StudentCode { get; set; } = string.Empty;

        public double AvgScore { get; set; }      // Điểm trung bình
        public int AttendedCount { get; set; }    // Số buổi đi học
        public int AbsentCount { get; set; }      // Số buổi nghỉ
        public int CommentCount { get; set; }     // Số lần nhận xét

        public int ScoreCount { get; set; }
    }
}