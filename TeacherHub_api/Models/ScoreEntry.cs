#region Usings
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
#endregion

namespace TeacherHub.Api.Models
{
    /// <summary>
    /// Represents a single score entry or comment for a student.
    /// (e.g., Student A, Math, 15-min test, 9.0)
    /// </summary>
    public class ScoreEntry
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        /// <summary>
        /// ID of the Student Profile.
        /// </summary>
        [BsonElement("studentId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string StudentId { get; set; } = string.Empty;

        /// <summary>
        /// ID of the Subject.
        /// </summary>
        [BsonElement("subjectId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string SubjectId { get; set; } = string.Empty;

        /// <summary>
        /// ID of the Teacher Profile who entered this score.
        /// </summary>
        [BsonElement("teacherId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string TeacherId { get; set; } = string.Empty;

        /// <summary>
        /// Type of score (e.g., "Midterm", "Final", "15min", "Comment").
        /// </summary>
        [BsonElement("scoreType")]
        public string ScoreType { get; set; } = string.Empty;

        /// <summary>
        /// The numeric score (nullable if it's just a comment).
        /// </summary>
        [BsonElement("scoreValue")]
        public double? ScoreValue { get; set; }

        /// <summary>
        /// A written comment (nullable).
        /// </summary>
        [BsonElement("comment")]
        public string? Comment { get; set; }

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("updatedAt")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}