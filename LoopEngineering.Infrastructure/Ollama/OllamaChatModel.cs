using System.Net.Http.Json;
using LoopEngineering.Core.Abstractions;
using LoopEngineering.Models;

namespace LoopEngineering.Infrastructure.Ollama;

public class OllamaChatModel : IChatModel
{
    private readonly HttpClient _httpClient;

    public OllamaChatModel(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> ChatAsync(string prompt, CancellationToken cancellationToken = default)
    {
        var request= new OllamaChatRequest
        {
            Model = "gpt-oss:latest",
            Stream = false,
            Messages = 
                [
                 new OllamaMessage
                     {
                         Role = "user",
                         Content = prompt
                     }
                ]
        };
        
        var response = await _httpClient.PostAsJsonAsync("/api/chat", request, cancellationToken);
        
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<OllamaChatResponse>(cancellationToken: cancellationToken);
        
        return result?.Message?.Content ?? "";
    }
}