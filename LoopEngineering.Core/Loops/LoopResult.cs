namespace LoopEngineering.Core.Loops;

public record LoopResult(
    bool Success,
    int Iterations,
    string FinalSolution,
    List<LoopIteration> History);