#region Usings
using System.Text.Json.Serialization;
#endregion

namespace TeacherHub.Api.Dtos.AI
{
    /// <summary>
    /// Represents a single choice in a multiple-choice question.
    /// </summary>
    public class AiChoiceDto
    {
        [JsonPropertyName("key")]
        public string Key { get; set; } = string.Empty; // e.g., "A", "B", "C", "D"

        [JsonPropertyName("text")]
        public string Text { get; set; } = string.Empty;
    }
}