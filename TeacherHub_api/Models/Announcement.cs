using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TeacherHub.Api.Models
{
    /// <summary>
    /// Represents an Announcement.
    /// </summary>
    public class Announcement
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        [BsonElement("title")]
        public string Title { get; set; } = string.Empty;

        [BsonElement("content")]
        public string Content { get; set; } = string.Empty;

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// The MongoDB ObjectId of the User who created this.
        /// </summary>
        [BsonElement("authorId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string AuthorId { get; set; } = string.Empty;

        /// <summary>
        /// Scope: "Global", "ClassRoom", "TeacherGroup"
        /// </summary>
        [BsonElement("scope")]
        public string Scope { get; set; } = string.Empty;

        /// <summary>
        /// The ID of the target (e.g., ClassRoomId). Null if Global.
        /// </summary>
        [BsonElement("targetId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? TargetId { get; set; }
    }
}