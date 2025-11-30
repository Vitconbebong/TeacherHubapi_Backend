using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TeacherHub.Api.Models
{
    /// <summary>
    /// Represents a Student's profile.
    /// This is linked to a parent's User account.
    /// </summary>
    public class Student
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!; // Đã sửa (không null)

        /// <summary>
        /// The MongoDB ObjectId of the parent's User account.
        /// </summary>
        [BsonElement("userId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// The MongoDB ObjectId of the ClassRoom.
        /// </summary>
        [BsonElement("classRoomId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ClassRoomId { get; set; } = string.Empty;

        /// <summary>
        /// The student's full name.
        /// </summary>
        [BsonElement("fullName")]
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// The student's date of birth.
        /// </summary>
        [BsonElement("dateOfBirth")]
        public DateTime? DateOfBirth { get; set; }

        /// <summary>
        /// A unique code for the student (Mã học sinh).
        /// </summary>
        [BsonElement("studentCode")]
        public string? StudentCode { get; set; }

        [BsonElement("status")]
        public string Status { get; set; } = "Active";
    }
}