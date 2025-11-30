using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TeacherHub.Api.Models
{
    /// <summary>
    /// Represents a ClassRoom (e.g., Lớp 1A, 2B).
    /// </summary>
    public class ClassRoom
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        /// <summary>
        /// The display name (e.g., "1A", "5C").
        /// </summary>
        [BsonElement("name")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// The MongoDB ObjectId of the GradeBlock this class belongs to.
        /// </summary>
        [BsonElement("gradeBlockId")]
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonIgnoreIfNull]
        public string GradeBlockId { get; set; }

        /// <summary>
        /// The MongoDB ObjectId of the (homeroom) Teacher.
        /// We will use this later. For now, it can be nullable.
        /// </summary>
        [BsonElement("homeroomTeacherId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? HomeroomTeacherId { get; set; }
    }
}