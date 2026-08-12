
using LoopEngineering.Core.Abstractions;
using LoopEngineering.Models;

namespace LoopEngineering.Core.Loops;

public class LoopEngine
{
    private readonly IChatModel _ollama;

    public LoopEngine(IChatModel ollama)
    {
        _ollama = ollama;
    }

    public async Task<LoopResult> RunAsync(string goal, int maxIterations = 5)
    {

        string currentSolution = "";
        List<LoopIteration> history = [];

        for (int iteration = 1; iteration <= maxIterations; iteration++)
        {
            var prompt = $"""
                          You are a senior C# software engineer.

                          GOAL:
                          {goal}

                          CURRENT SOLUTION:
                          {currentSolution}

                          Produce an improved solution.

                          Requirements:
                          - Use modern C#
                          - Keep the design simple
                          - Explain important decisions
                          - Return production-quality code
                          """;


            currentSolution = await _ollama.ChatAsync(prompt);

            var reviewPrompt = $"""
                                Review the following solution.

                                GOAL:
                                {goal}

                                SOLUTION:
                                {currentSolution}

                                Decide whether the solution satisfies the goal.

                                Return exactly one of:

                                PASS

                                or

                                FAIL: <short explanation>
                                """;

            var review = await _ollama.ChatAsync(reviewPrompt);

            history.Add(new LoopIteration(iteration, currentSolution, review));



            // CurrentCulture	0	
            // Compare strings using culture-sensitive sort rules and the current culture.
            //
            //     CurrentCultureIgnoreCase	1	
            // Compare strings using culture-sensitive sort rules, the current culture, and ignoring the case of the strings being compared.
            //
            //     InvariantCulture	2	
            // Compare strings using culture-sensitive sort rules and the invariant culture.
            //
            //     InvariantCultureIgnoreCase	3	
            // Compare strings using culture-sensitive sort rules, the invariant culture, and ignoring the case of the strings being compared.
            //
            //     Ordinal	4	
            // Compare strings using ordinal (binary) sort rules.
            //
            //     OrdinalIgnoreCase	5	
            // Compare strings using ordinal (binary) sort rules and ignoring the case of the strings being compared.
            //     

            if (review.Trim().StartsWith("PASS", StringComparison.OrdinalIgnoreCase))
            {
                return new LoopResult(true, iteration, currentSolution, history);
            }

            currentSolution += $"""

                                REVIEW FEEDBACK:

                                {review}
                                """;
        }

            return new LoopResult(
                false,
                maxIterations,
                currentSolution,
                history);
        
    }
}