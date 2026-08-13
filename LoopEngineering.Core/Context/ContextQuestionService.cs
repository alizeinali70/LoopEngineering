using LoopEngineering.Core.Abstractions;

namespace LoopEngineering.Core.Context;

public class ContextQuestionService
{
    private readonly IChatModel _chatModel;
    private readonly IContextService _contextService;

    public ContextQuestionService(
        IChatModel chatModel,
        IContextService contextService)
    {
        _chatModel = chatModel;
        _contextService = contextService;
    }

    public async Task<string> AskAsync(
        string question,
        CancellationToken cancellationToken = default)
    {
        var context =
            await _contextService.GetContextAsync(
                cancellationToken);

        var prompt = $"""
                      Answer the question using only the provided context.

                      If the answer cannot be found in the context,
                      say:

                      "I cannot find this information in the provided context."

                      CONTEXT:
                      {context}

                      QUESTION:
                      {question}
                      """;

        return await _chatModel.ChatAsync(
            prompt,
            cancellationToken);
    }
}