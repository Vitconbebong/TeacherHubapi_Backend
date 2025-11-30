#region Usings
using System.Text.Json.Serialization;
#endregion

namespace TeacherHub.Api.Dtos.AI
{
    /// <summary>
    /// Represents a single question (multiple choice or essay) in the exam.
    /// </summary>
    public class AiQuestionDto
    {
        [JsonPropertyName("questionText")]
        public string QuestionText { get; set; } = string.Empty;

        // Dùng cho trắc nghiệm (sẽ rỗng nếu là tự luận)
        [JsonPropertyName("choices")]
        public List<AiChoiceDto> Choices { get; set; } = new List<AiChoiceDto>();

        // Dùng cho cả 2 (đáp án trắc nghiệm hoặc gợi ý chấm tự luận)
        [JsonPropertyName("answer")]
        public string Answer { get; set; } = string.Empty;
    }
}