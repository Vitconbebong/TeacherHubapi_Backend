using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TeacherHub.Api.Models
{
    public class ChatMessage
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        [BsonElement("senderId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string SenderId { get; set; } = string.Empty;

        [BsonElement("receiverId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ReceiverId { get; set; } = string.Empty;

        [BsonElement("content")]
        public string Content { get; set; } = string.Empty;

        // --- CÁC TRƯỜNG MỚI ---
        [BsonElement("type")]
        public string Type { get; set; } = "Text"; // "Text", "Image", "File"

        [BsonElement("fileUrl")]
        public string? FileUrl { get; set; } // URL ảnh/file (nếu có)

        [BsonElement("isDeleted")]
        public bool IsDeleted { get; set; } = false; // Đánh dấu đã xóa (Soft Delete)

        [BsonElement("isEdited")]
        public bool IsEdited { get; set; } = false; // Đã từng sửa chưa?

        [BsonElement("editHistory")]
        public List<string> EditHistory { get; set; } = new List<string>(); // Lưu nội dung cũ
        // ---------------------

        [BsonElement("sentAt")]
        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        [BsonElement("isRead")]
        public bool IsRead { get; set; } = false;
    }
}