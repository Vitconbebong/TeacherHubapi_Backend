#region Usings
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using MongoDB.Driver;
// using Microsoft.VisualBasic; // <-- Không cần using này
using TeacherHub.Api.Dtos;
using TeacherHub.Api.Dtos.AI;
using TeacherHub.Api.Models;
#endregion

namespace TeacherHub.Api.Services
{
    public class AiService : IAiService
    {
        #region Fields

        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _geminiApiKey;
        private readonly string _geminiModel;
        private readonly IMongoCollection<AiInteraction> _historyCollection;

        #endregion

        #region Constructor

        public AiService(IConfiguration configuration, IHttpClientFactory httpClientFactory, IMongoDatabase database)
        {
            _geminiApiKey = configuration["AI:GeminiApiKey"]!;
            _geminiModel = configuration["AI:Model"] ?? "gemini-1.5-pro-latest";
            _httpClientFactory = httpClientFactory;

            if (string.IsNullOrEmpty(_geminiApiKey))
            {
                throw new ArgumentNullException(nameof(_geminiApiKey), "Gemini API Key is not configured.");
            }

            _historyCollection = database.GetCollection<AiInteraction>("AiHistory");
        }

        #endregion

        #region Public Methods

        public async Task<(bool IsSuccess, object Data)> GenerateExamAsync(GenerateExamDto dto, string userId)
        {
            try
            {
                // 1. Build the NEW JSON Prompt
                string prompt = BuildExamJsonPrompt(dto);

                // 2. Configure the HTTP client and URL
                var client = _httpClientFactory.CreateClient("Gemini");
                // (URL này chính xác cho model "gemini-1.5-pro-latest")
                var apiUrl = $"https://generativelanguage.googleapis.com/v1/models/{_geminiModel}:generateContent?key={_geminiApiKey}";

                // 3. Create the request body (JSON)
                var requestBody = new GeminiRequest
                {
                    Contents = new List<GeminiContent>
                    {
                        new GeminiContent { Parts = new List<GeminiPart> { new GeminiPart { Text = prompt } } }
                    },
                    GenerationConfig = new GeminiGenerationConfig
                    {
                        ResponseMimeType = "application/json"
                    }
                };

                // 4. Call the API
                var response = await client.PostAsJsonAsync(apiUrl, requestBody);
                if (!response.IsSuccessStatusCode)
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    return (false, $"AI API Error: {response.StatusCode} - {errorContent}");
                }

                // 5. Extract the text
                var geminiResponse = await response.Content.ReadFromJsonAsync<GeminiResponse>();
                if (geminiResponse == null || geminiResponse.Candidates == null || !geminiResponse.Candidates.Any())
                {
                    return (false, "AI returned an empty or invalid response.");
                }

                string generatedText = geminiResponse.Candidates.First().Content.Parts.First().Text;

                // 6. Parse the JSON string
                AiExamResponseDto? generatedExam;
                try
                {
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    generatedExam = JsonSerializer.Deserialize<AiExamResponseDto>(generatedText, options);

                    if (generatedExam == null) return (false, "AI returned empty JSON.");
                }
                catch (JsonException jsonEx)
                {
                    return (false, $"Failed to parse AI JSON response: {jsonEx.Message}. Raw text: {generatedText}");
                }

                // 7. Save to History
                var historyEntry = new AiInteraction
                {
                    UserId = userId,
                    Feature = "ExamGeneration",
                    Prompt = prompt,
                    Response = generatedText,
                    CreatedAt = DateTime.UtcNow
                };
                await _historyCollection.InsertOneAsync(historyEntry);

                // 8. Return the PARSED OBJECT
                return (true, generatedExam);
            }
            catch (Exception ex)
            {
                return (false, $"AI generation failed: {ex.Message}");
            }
        }


        public async Task<List<AiInteraction>> GetMyAiHistoryAsync(string userId)
        {
            return await _historyCollection.Find(h => h.UserId == userId)
               .SortByDescending(h => h.CreatedAt)
               .ToListAsync();
        }

        public async Task<(bool IsSuccess, string Data)> GenerateLessonPlanAsync(GenerateLessonPlanDto dto, string userId)
        {
            try
            {
                // 1. Build the Prompt
                string prompt = BuildLessonPlanPrompt(dto);

                // 2. Configure the HTTP client and URL
                var client = _httpClientFactory.CreateClient("Gemini");

                // --- SỬA LỖI TYPO "generativelangugae" ---
                var apiUrl = $"https://generativelanguage.googleapis.com/v1/models/{_geminiModel}:generateContent?key={_geminiApiKey}";

                // 3. Create the request body (JSON)
                var requestBody = new GeminiRequest
                {
                    Contents = new List<GeminiContent>
                    {
                        new GeminiContent { Parts = new List<GeminiPart> { new GeminiPart { Text = prompt } } }
                    },
                    GenerationConfig = new GeminiGenerationConfig
                    {
                        ResponseMimeType = "text/plain"
                    }
                };

                // 4. Call the API
                var response = await client.PostAsJsonAsync(apiUrl, requestBody);
                if (!response.IsSuccessStatusCode)
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    return (false, $"AI API Error: {response.StatusCode} - {errorContent}");
                }

                // 5. Extract the text
                var geminiResponse = await response.Content.ReadFromJsonAsync<GeminiResponse>();
                if (geminiResponse == null || geminiResponse.Candidates == null || !geminiResponse.Candidates.Any())
                {
                    return (false, "AI returned an empty or invalid response.");
                }

                string generatedText = geminiResponse.Candidates.First().Content.Parts.First().Text;

                // 6. Save to History
                var historyEntry = new AiInteraction
                {
                    UserId = userId,
                    Feature = "LessonPlanGeneration",
                    Prompt = prompt,
                    Response = generatedText,
                    CreatedAt = DateTime.UtcNow
                };
                await _historyCollection.InsertOneAsync(historyEntry);

                // 7. Return the text
                return (true, generatedText);
            }
            catch (Exception ex)
            {
                return (false, $"AI generation failed: {ex.Message}");
            }
        }

        public async Task<(bool IsSuccess, string Data)> GenerateChatResponseAsync(ChatAiDto dto)
        {
            try
            {
                // 1. Configure the HTTP client and URL
                var client = _httpClientFactory.CreateClient("Gemini");
                var apiUrl = $"https://generativelanguage.googleapis.com/v1/models/{_geminiModel}:generateContent?key={_geminiApiKey}";

                // 2. Build the request body from history
                var requestBody = new GeminiRequest
                {
                    Contents = new List<GeminiContent>(),
                    GenerationConfig = new GeminiGenerationConfig
                    {
                        ResponseMimeType = "text/plain"
                    }
                };

                // 2a. Add all old history
                foreach (var item in dto.History)
                {
                    requestBody.Contents.Add(new GeminiContent
                    {
                        Role = item.Role, // "user" hoặc "model"
                        Parts = new List<GeminiPart> { new GeminiPart { Text = item.Text } }
                    });
                }

                // 2b. Add the new prompt
                requestBody.Contents.Add(new GeminiContent
                {
                    Role = "user",
                    Parts = new List<GeminiPart> { new GeminiPart { Text = dto.Prompt } }
                });

                // 3. Call the API
                var response = await client.PostAsJsonAsync(apiUrl, requestBody);
                if (!response.IsSuccessStatusCode)
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    return (false, $"AI API Error: {response.StatusCode} - {errorContent}");
                }

                // 4. Extract the text
                var geminiResponse = await response.Content.ReadFromJsonAsync<GeminiResponse>();
                if (geminiResponse == null || geminiResponse.Candidates == null || !geminiResponse.Candidates.Any())
                {
                    return (false, "AI returned an empty or invalid response.");
                }

                string generatedText = geminiResponse.Candidates.First().Content.Parts.First().Text;

                // 5. Return the text (KHÔNG LƯU LỊCH SỬ VÀO DB)
                return (true, generatedText);
            }
            catch (Exception ex)
            {
                return (false, $"AI generation failed: {ex.Message}");
            }
        }
        #endregion

        #region Private Helpers

        private string BuildExamJsonPrompt(GenerateExamDto dto)
        {
            // ... (Hàm này giữ nguyên)
            var sb = new StringBuilder();
            sb.AppendLine("BẠN LÀ MỘT GIÁO VIÊN TIỂU HỌC NHIỀU KINH NGHIỆM TẠI VIỆT NAM.");
            sb.AppendLine("Hãy soạn một đề kiểm tra dựa trên các yêu cầu sau:");
            sb.AppendLine("---");
            sb.AppendLine($"**Môn học:** {dto.Subject}");
            sb.AppendLine($"**Lớp:** {dto.GradeLevel}");
            sb.AppendLine($"**Chủ đề:** {dto.Topic}");
            sb.AppendLine($"**Số câu trắc nghiệm:** {dto.NumMultipleChoice}");
            sb.AppendLine($"**Số câu tự luận:** {dto.NumEssay}");

            if (!string.IsNullOrEmpty(dto.ExtraInstructions))
            {
                sb.AppendLine($"**Yêu cầu thêm:** {dto.ExtraInstructions}");
            }
            sb.AppendLine("---");
            sb.AppendLine("YÊU CẦU ĐỊNH DẠNG ĐẦU RA: Chỉ trả về MỘT chuỗi JSON hợp lệ, KHÔNG BAO GIỜ dùng Markdown (ví dụ: ```json ... ```).");
            sb.AppendLine("Cấu trúc JSON phải tuân thủ nghiêm ngặt theo mẫu sau:");
            sb.AppendLine(@"{");
            sb.AppendLine(@"  ""title"": ""ĐỀ KIỂM TRA (Tên đề)..."",");
            sb.AppendLine(@"  ""subject"": ""(Tên môn học)"",");
            sb.AppendLine(@"  ""gradeLevel"": (Số lớp),");
            sb.AppendLine(@"  ""topic"": ""(Tên chủ đề)"",");
            sb.AppendLine(@"  ""multipleChoiceQuestions"": [");
            sb.AppendLine(@"    {");
            sb.AppendLine(@"      ""questionText"": ""Nội dung câu hỏi 1...?"",");
            sb.AppendLine(@"      ""choices"": [");
            sb.AppendLine(@"        { ""key"": ""A"", ""text"": ""Nội dung đáp án A"" },");
            sb.AppendLine(@"        { ""key"": ""B"", ""text"": ""Nội dung đáp án B"" }");
            sb.AppendLine(@"      ],");
            sb.AppendLine(@"      ""answer"": ""(Chỉ ghi đáp án đúng, ví dụ: 'A')""");
            sb.AppendLine(@"    }");
            sb.AppendLine(@"  ],");
            sb.AppendLine(@"  ""essayQuestions"": [");
            sb.AppendLine(@"    {");
            sb.AppendLine(@"      ""questionText"": ""Nội dung câu hỏi tự luận 1...?"",");
            sb.AppendLine(@"      ""choices"": [],");
            sb.AppendLine(@"      ""answer"": ""(Gợi ý đáp án và thang điểm chi tiết)""");
            sb.AppendLine(@"    }");
            sb.AppendLine(@"  ]");
            sb.AppendLine(@"}");

            return sb.ToString();
        }

        private string BuildLessonPlanPrompt(GenerateLessonPlanDto dto)
        {
            // ... (Hàm này giữ nguyên)
            var sb = new StringBuilder();
            sb.AppendLine("BẠN LÀ MỘT CHUYÊN GIA SOẠN GIÁO ÁN TIỂU HỌC TẠI VIỆT NAM.");
            sb.AppendLine("Hãy soạn một giáo án chi tiết dựa trên các yêu cầu sau:");
            sb.AppendLine("---");
            sb.AppendLine($"**Môn học:** {dto.Subject}");
            sb.AppendLine($"**Lớp:** {dto.GradeLevel}");
            sb.AppendLine($"**Tên bài học:** {dto.LessonTitle}");

            if (dto.TemplateStandard.ToLower() == "bắc ninh")
            {
                sb.AppendLine("**Yêu cầu bắt buộc:** Giáo án phải tuân thủ nghiêm ngặt theo mẫu giáo án chuẩn của Bộ Giáo dục tỉnh Bắc Ninh.");
                sb.AppendLine("Cấu trúc phải bao gồm các mục: I. MỤC TIÊU, II. CHUẨN BỊ, III. CÁC HOẠT ĐỘNG DẠY HỌC CHỦ YẾU (Khởi động, Khám phá, Luyện tập, Vận dụng), IV. ĐIỀU CHỈNH SAU BÀI DẠY.");
            }

            if (!string.IsNullOrEmpty(dto.ExtraInstructions))
            {
                sb.AppendLine($"**Yêu cầu thêm:** {dto.ExtraInstructions}");
            }
            sb.AppendLine("---");
            sb.AppendLine("ĐỊNH DẠNG ĐẦU RA: Sử dụng Markdown, trình bày rõ ràng, chi tiết từng hoạt động của giáo viên và học sinh.");

            return sb.ToString();
        }
        #endregion

        #region JSON Helper Classes (Nested)

        private class GeminiRequest
        {
            [JsonPropertyName("contents")]
            public List<GeminiContent> Contents { get; set; } = new List<GeminiContent>();

            [JsonPropertyName("generationConfig")]
            public GeminiGenerationConfig? GenerationConfig { get; set; }
        }

        private class GeminiGenerationConfig
        {
            [JsonPropertyName("responseMimeType")]
            public string ResponseMimeType { get; set; } = "text/plain";
        }

        // --- SỬA LỖI TRÙNG LẶP: Gộp 2 class GeminiContent làm 1 ---
        private class GeminiContent
        {
            [JsonPropertyName("parts")]
            public List<GeminiPart> Parts { get; set; } = new List<GeminiPart>();

            [JsonPropertyName("role")]
            public string? Role { get; set; } // Thuộc tính cho Chat
        }

        private class GeminiPart
        {
            [JsonPropertyName("text")]
            public string Text { get; set; } = string.Empty;
        }

        private class GeminiResponse
        {
            [JsonPropertyName("candidates")]
            public List<GeminiCandidate>? Candidates { get; set; }
        }

        private class GeminiCandidate
        {
            [JsonPropertyName("content")]
            public GeminiContent Content { get; set; } = new GeminiContent();
        }

        // --- ĐÃ XÓA CLASS "GeminiContent" BỊ TRÙNG LẶP Ở ĐÂY ---

        #endregion
    }
}