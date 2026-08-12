using System.Text.Json.Serialization;

namespace LoopEngineering.Models;

public class OllamaChatRequest
{
    [JsonPropertyName("model")]
    public string Model { get; set; } = "";
    
    [JsonPropertyName("messages")]
    public List<OllamaMessage> Messages { get; set; } = [];
    
    [JsonPropertyName("stream")]
    public bool Stream { get; set; } 
}