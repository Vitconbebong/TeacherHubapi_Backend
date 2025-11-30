#region Usings
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
#endregion

namespace TeacherHub.Api.Dtos.AI
{
    /// <summary>
    /// DTO for sending a new chat message to the AI, including history.
    /// </summary>
    public class ChatAiDto
    {
        [Required]
        [JsonPropertyName("prompt")]
        public string Prompt { get; set; } = string.Empty; // The new message

        [JsonPropertyName("history")]
        public List<ChatAiHistoryItemDto> History { get; set; } = new List<ChatAiHistoryItemDto>();
    }
}