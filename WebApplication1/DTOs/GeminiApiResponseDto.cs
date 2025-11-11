using System.Text.Json.Serialization;

namespace WebApplication1.DTOs
{
    public class GeminiApiResponseDto
    {
        [JsonPropertyName("candidates")]
        public List<CandidateDto>? Candidates { get; set; }
    }

    public class CandidateDto
    {
        [JsonPropertyName("content")]
        public ContentResponseDto? Content { get; set; }
    }

    public class ContentResponseDto
    {
        [JsonPropertyName("parts")]
        public List<PartResponseDto>? Parts { get; set; }
    }

    public class PartResponseDto
    {
        [JsonPropertyName("text")]
        public string? Text { get; set; }
    }
}

