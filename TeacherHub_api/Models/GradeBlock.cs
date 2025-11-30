using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TeacherHub.Api.Models
{
    /// <summary>
    /// Represents a Grade Block (e.g., Khối 1, Khối 2).
    /// </summary>
    public class GradeBlock
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        /// <summary>
        /// The display name (e.g., "Khối 1").
        /// </summary>
        [BsonElement("name")]
        public string Name { get; set; } = string.Empty;

        /// <key>
        /// A numeric value for sorting and identification (e.g., 1, 2, 3, 4, 5).
        /// </key>
        [BsonElement("level")]
        public int Level { get; set; }
    }
}