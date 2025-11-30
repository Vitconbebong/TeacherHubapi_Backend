#region Usings
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
#endregion

namespace TeacherHub.Api.Models
{
    /// <summary>
    /// Stores a record of a single interaction with the AI.
    /// </summary>
    public class AiInteraction
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        /// <summary>
        /// The User ID (from token) of the person who made the request.
        /// </summary>
        [BsonElement("userId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// The feature used (e.g., "ExamGeneration", "LessonPlanGeneration").
        /// </summary>
        [BsonElement("feature")]
        public string Feature { get; set; } = string.Empty;

        /// <summary>
        /// The full prompt sent to the AI.
        /// </summary>
        [BsonElement("prompt")]
        public string Prompt { get; set; } = string.Empty;

        /// <summary>
        /// The full text response from the AI.
        /// </summary>
        [BsonElement("response")]
        public string Response { get; set; } = string.Empty;

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}