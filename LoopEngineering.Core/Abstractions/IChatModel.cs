namespace LoopEngineering.Core.Abstractions;

public interface IChatModel
{
    Task<string> ChatAsync(string prompt, CancellationToken cancellationToken = default);
}