#region Usings
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
#endregion

namespace TeacherHub.Api.Models
{
    /// <summary>
    /// Represents a Timetable version (e.g., "Học kỳ 1 2025-2026").
    /// </summary>
    public class Timetable
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        [BsonElement("name")]
        public string Name { get; set; } = string.Empty;

        [BsonElement("academicYear")]
        public string AcademicYear { get; set; } = string.Empty; // e.g., "2025-2026"

        [BsonElement("semester")]
        public int Semester { get; set; } // 1 or 2

        [BsonElement("isPublished")]
        public bool IsPublished { get; set; } = false;

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}