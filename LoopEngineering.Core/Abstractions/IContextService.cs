namespace LoopEngineering.Core.Abstractions;

public interface IContextService
{
    Task<string> GetContextAsync(
        CancellationToken cancellationToken = default);
}