using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TeacherHub.Api.Models
{
    /// <summary>
    /// Represents a Teacher Group (e.g., Tổ Toán, Tổ Tự nhiên).
    /// </summary>
    public class TeacherGroup
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        /// <summary>
        /// The display name (e.g., "Tổ Toán-Tin").
        /// </summary>
        [BsonElement("name")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Description of the group's responsibilities.
        /// </summary>
        [BsonElement("description")]
        public string? Description { get; set; }
    }
}