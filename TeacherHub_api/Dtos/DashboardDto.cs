namespace TeacherHub.Api.Dtos
{
    public class DashboardDto
    {
        // Các con số thẻ (KPI Cards)
        public int TotalStudents { get; set; }
        public int TotalClasses { get; set; }
        public int TotalSchedulesThisMonth { get; set; }

        // Danh sách lịch dạy hôm nay (để nhắc việc)
        public List<WorkScheduleDto> TodaySchedules { get; set; } = new List<WorkScheduleDto>();

        // Dữ liệu cho Biểu đồ (Ví dụ: Số học sinh mỗi lớp)
        public List<ClassStatDto> ClassStats { get; set; } = new List<ClassStatDto>();
    }

    public class WorkScheduleDto // DTO rút gọn cho lịch
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string ClassName { get; set; } = string.Empty;
    }

    public class ClassStatDto
    {
        public string ClassName { get; set; } = string.Empty;
        public int StudentCount { get; set; }
    }
}