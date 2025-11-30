#region Usings
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
#endregion

namespace TeacherHub.Api.Models
{
    /// <summary>
    /// Represents a single Lesson Slot in a Timetable.
    /// (e.g., Lớp 1A, Thứ 2, Tiết 1, Toán, GV A)
    /// </summary>
    public class LessonSlot
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        /// <summary>
        /// ID of the Timetable this lesson belongs to.
        /// </summary>
        [BsonElement("timetableId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string TimetableId { get; set; } = string.Empty;

        /// <summary>
        /// Day of the week (2 = Monday, 3 = Tuesday, ..., 7 = Saturday)
        /// </summary>
        [BsonElement("dayOfWeek")]
        public int DayOfWeek { get; set; }

        /// <summary>
        /// Lesson number (e.g., 1, 2, 3... 8)
        /// </summary>
        [BsonElement("lessonNumber")]
        public int LessonNumber { get; set; }

        [BsonElement("classRoomId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ClassRoomId { get; set; } = string.Empty;

        [BsonElement("subjectId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string SubjectId { get; set; } = string.Empty;

        /// <summary>
        /// Teacher Profile ID
        /// </summary>
        [BsonElement("teacherId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string TeacherId { get; set; } = string.Empty;
    }
}