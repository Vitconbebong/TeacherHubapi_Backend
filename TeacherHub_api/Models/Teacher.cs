using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TeacherHub.Api.Models
{
    /// <summary>
    /// Represents a Teacher's professional profile.
    /// This is linked to a User account.
    /// </summary>
    public class Teacher
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        /// <summary>
        /// The MongoDB ObjectId of the corresponding User account.
        /// </summary>
        [BsonElement("userId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// The MongoDB ObjectId of the TeacherGroup (Tổ chuyên môn).
        /// </summary>
        [BsonElement("teacherGroupId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string TeacherGroupId { get; set; } = string.Empty;

        /// <summary>
        /// List of Subject IDs that this teacher can teach.
        /// </summary>
        [BsonElement("subjectIds")]
        [BsonRepresentation(BsonType.ObjectId)]
        public List<string> SubjectIds { get; set; } = new List<string>();

        /// <summary>
        /// Phone number for contact.
        /// </summary>
        [BsonElement("phone")]
        public string? Phone { get; set; }
    }
}