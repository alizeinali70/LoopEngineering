using System.Text.Json.Serialization;

namespace LoopEngineering.Infrastructure.Ollama;

public class OllamaChatResponse
{
    [JsonPropertyName("message")]
    public OllamaMessage? Message { get; set; }
}