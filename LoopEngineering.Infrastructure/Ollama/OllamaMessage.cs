using System.Text.Json.Serialization;

namespace LoopEngineering.Models;

public class OllamaMessage
{
    [JsonPropertyName("role")]
    public string Role { get; set; } = "";
    
    [JsonPropertyName("content")]
    public string Content { get; set; } = "";
}