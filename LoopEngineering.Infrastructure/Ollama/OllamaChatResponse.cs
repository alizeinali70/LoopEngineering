using System.Text.Json.Serialization;

namespace LoopEngineering.Models;

public class OllamaChatResponse
{
    [JsonPropertyName("message")]
    public OllamaMessage? Message { get; set; }
}