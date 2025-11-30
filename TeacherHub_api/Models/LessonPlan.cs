#region Usings
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
#endregion

namespace TeacherHub.Api.Models
{
    /// <summary>
    /// Represents a Lesson Plan file uploaded by a teacher.
    /// </summary>
    public class LessonPlan
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        /// <summary>
        /// ID of the Teacher Profile.
        /// </summary>
        [BsonElement("teacherId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string TeacherId { get; set; } = string.Empty;

        /// <summary>
        /// ID of the Subject.
        /// </summary>
        [BsonElement("subjectId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string SubjectId { get; set; } = string.Empty;

        [BsonElement("title")]
        public string Title { get; set; } = string.Empty;

        [BsonElement("description")]
        public string? Description { get; set; }

        /// <summary>
        /// The original name of the uploaded file (e.g., "Giao An Toan Tuan 1.docx").
        /// </summary>
        [BsonElement("originalFileName")]
        public string OriginalFileName { get; set; } = string.Empty;

        /// <summary>
        /// The relative URL path to access the file (e.g., "/uploads/lessonplan_uuid.docx").
        /// </summary>
        [BsonElement("filePath")]
        public string FilePath { get; set; } = string.Empty;

        /// <summary>
        /// The file content type (e.g., "application/pdf").
        /// </summary>
        [BsonElement("contentType")]
        public string ContentType { get; set; } = string.Empty;

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}