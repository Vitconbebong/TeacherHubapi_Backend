namespace TeacherHub.Api.Dtos
{
    public class AttendanceRecordDto
    {
        public string StudentId { get; set; } = string.Empty;
        public bool IsPresent { get; set; }
        public string? Note { get; set; }
    }

    public class UpdateAttendanceDto
    {
        public string? LessonLog { get; set; }
        public List<AttendanceRecordDto> Attendance { get; set; } = new List<AttendanceRecordDto>();
    }
}