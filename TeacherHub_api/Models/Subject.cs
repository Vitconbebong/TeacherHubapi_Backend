using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TeacherHub.Api.Models
{
    /// <summary>
    /// Represents a Subject (e.g., Math, Science) in the school.
    /// </summary>
    public class Subject
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        /// <summary>
        /// The official name of the subject (e.g., "Toán học").
        /// </summary>
        [BsonElement("name")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// A unique code for the subject (e.g., "MATH").
        /// </summary>
        [BsonElement("code")]
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Type of subject: "Main" (chính) or "Secondary" (phụ).
        /// As requested in the plan.
        /// </summary>
        [BsonElement("type")]
        public string Type { get; set; } = "Secondary";

        /// <summary>
        /// Number of lessons per week (optional, can be set later).
        /// </summary>
        [BsonElement("lessonsPerWeek")]
        public int LessonsPerWeek { get; set; } = 2;
    }
}