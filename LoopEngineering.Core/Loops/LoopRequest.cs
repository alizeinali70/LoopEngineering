namespace LoopEngineering.Core.Loops;

public record LoopRequest(
    string Goal,
    int MaxIterations = 5);