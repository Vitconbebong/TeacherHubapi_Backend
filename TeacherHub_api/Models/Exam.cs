#region Usings
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
#endregion

namespace TeacherHub.Api.Models
{
    /// <summary>
    /// Represents an Exam file uploaded by a teacher.
    /// </summary>
    public class Exam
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

        /// <summary>
        /// e.g., "Đề thi cuối kỳ", "Đề 15 phút"
        /// </summary>
        [BsonElement("title")]
        public string Title { get; set; } = string.Empty;

        [BsonElement("description")]
        public string? Description { get; set; }

        [BsonElement("originalFileName")]
        public string OriginalFileName { get; set; } = string.Empty;

        /// <summary>
        /// The relative URL path to access the file.
        /// </summary>
        [BsonElement("filePath")]
        public string FilePath { get; set; } = string.Empty;

        [BsonElement("contentType")]
        public string ContentType { get; set; } = string.Empty;

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}