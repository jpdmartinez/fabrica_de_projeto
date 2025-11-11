using System.Text.Json.Serialization;

namespace WebApplication1.DTOs
{
    public class GeminiRequestDto
    {
        [JsonPropertyName("contents")]
        public List<ContentDto> Contents { get; set; } = new();

        [JsonPropertyName("generationConfig")]
        public GenerationConfigDto GenerationConfig { get; set; } = new();

        [JsonPropertyName("systemInstruction")]
        public SystemInstructionDto SystemInstruction { get; set; } = new();
    }

    public class ContentDto
    {
        [JsonPropertyName("role")]
        public string Role { get; set; } = "user";

        [JsonPropertyName("parts")]
        public List<PartDto> Parts { get; set; } = new();
    }

    public class PartDto
    {
        [JsonPropertyName("inlineData")]
        public InlineDataDto? InlineData { get; set; }

        [JsonPropertyName("text")]
        public string? Text { get; set; }
    }

    public class InlineDataDto
    {
        [JsonPropertyName("mimeType")]
        public string MimeType { get; set; } = "image/jpeg";

        [JsonPropertyName("data")]
        public string Data { get; set; } = string.Empty;
    }

    public class GenerationConfigDto
    {
        [JsonPropertyName("temperature")]
        public double Temperature { get; set; } = 0;

        [JsonPropertyName("responseMimeType")]
        public string ResponseMimeType { get; set; } = "application/json";

        [JsonPropertyName("responseSchema")]
        public ResponseSchemaDto ResponseSchema { get; set; } = new();
    }

    public class ResponseSchemaDto
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = "object";

        [JsonPropertyName("required")]
        public List<string> Required { get; set; } = new()
        {
            "cabecalho",
            "dados_veiculo",
            "dados_condutor",
            "infracao",
            "dados_agente",
            "assinatura_recebedor"
        };

        [JsonPropertyName("properties")]
        public Dictionary<string, PropertyDto> Properties { get; set; } = new();
    }

    public class PropertyDto
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = "object";

        [JsonPropertyName("properties")]
        public Dictionary<string, PropertyDetailDto>? Properties { get; set; }
    }

    public class PropertyDetailDto
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = "string";
    }

    public class SystemInstructionDto
    {
        [JsonPropertyName("parts")]
        public List<SystemInstructionPartDto> Parts { get; set; } = new();
    }

    public class SystemInstructionPartDto
    {
        [JsonPropertyName("text")]
        public string Text { get; set; } = string.Empty;
    }
}

