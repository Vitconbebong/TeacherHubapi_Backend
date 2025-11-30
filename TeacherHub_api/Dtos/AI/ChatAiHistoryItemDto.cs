#region Usings
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
#endregion

namespace TeacherHub.Api.Dtos.AI
{
    /// <summary>
    /// Represents one part of the chat history (either from user or AI).
    /// </summary>
    public class ChatAiHistoryItemDto
    {
        [Required]
        [JsonPropertyName("role")]
        // Role must be "user" or "model"
        public string Role { get; set; } = string.Empty;

        [Required]
        [JsonPropertyName("text")]
        public string Text { get; set; } = string.Empty;
    }
}