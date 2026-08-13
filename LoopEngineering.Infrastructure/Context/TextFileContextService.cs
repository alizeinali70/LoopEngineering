using LoopEngineering.Core.Abstractions;

namespace LoopEngineering.Infrastructure.Context;

public class TextFileContextService : IContextService
{
    private readonly string _filePath;

    public TextFileContextService(string filePath)
    {
        _filePath = filePath;
    }

    public async Task<string> GetContextAsync(
        CancellationToken cancellationToken = default)
    {
        if (!File.Exists(_filePath))
        {
            throw new FileNotFoundException(
                $"Context file was not found: {_filePath}");
        }

        return await File.ReadAllTextAsync(
            _filePath,
            cancellationToken);
    }
}