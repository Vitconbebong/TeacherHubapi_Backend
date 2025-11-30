#region Usings
using System.Text.Json.Serialization;
#endregion

namespace TeacherHub.Api.Dtos.AI
{
    /// <summary>
    /// Represents the complete JSON structure of an AI-generated exam.
    /// </summary>
    public class AiExamResponseDto
    {
        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("subject")]
        public string Subject { get; set; } = string.Empty;

        [JsonPropertyName("gradeLevel")]
        public int GradeLevel { get; set; }

        [JsonPropertyName("topic")]
        public string Topic { get; set; } = string.Empty;

        [JsonPropertyName("multipleChoiceQuestions")]
        public List<AiQuestionDto> MultipleChoiceQuestions { get; set; } = new List<AiQuestionDto>();

        [JsonPropertyName("essayQuestions")]
        public List<AiQuestionDto> EssayQuestions { get; set; } = new List<AiQuestionDto>();
    }
}