# Loop Engineering with C# and Ollama

A learning project for building a **Loop Engineering** workflow using **C#**, **ASP.NET Core**, and **Ollama**.

The goal is to move beyond a simple:

```text
Prompt -> LLM -> Answer
```

workflow and build an agent loop that can:

```text
Goal
  ↓
Generate
  ↓
Verify
  ↓
Pass?
 ├─ Yes -> Done
 └─ No  -> Feedback -> Improve -> Verify again
```

---

## Project Structure

```text
LoopEngineering/
│
├── LoopEngineering.Api
│   ├── Program.cs
│   └── Endpoints/
│
├── LoopEngineering.Core
│   ├── Abstractions/
│   │   └── IChatModel.cs
│   ├── Agents/
│   ├── Loops/
│   ├── Tools/
│   ├── Verification/
│   └── Models/
│
├── LoopEngineering.Infrastructure
│   ├── Ollama/
│   │   ├── OllamaChatModel.cs
│   │   ├── OllamaChatRequest.cs
│   │   ├── OllamaChatResponse.cs
│   │   └── OllamaMessage.cs
│   ├── FileSystem/
│   └── ProcessExecution/
│
└── LoopEngineering.Tests
```

---

## Architecture

The project separates business logic from infrastructure.

```text
LoopEngineering.Core
        ▲
        │
        │ implements abstractions
        │
LoopEngineering.Infrastructure

LoopEngineering.Api
        │
        └── wires dependencies together
```

### Core

`LoopEngineering.Core` contains the application logic.

It should not depend directly on Ollama.

Examples:

- loop orchestration
- agents
- verification rules
- tool abstractions
- shared models
- interfaces such as `IChatModel`

### Infrastructure

`LoopEngineering.Infrastructure` contains concrete integrations.

Examples:

- Ollama
- file system access
- process execution
- `dotnet build`
- `dotnet test`

### API

`LoopEngineering.Api` exposes the application through ASP.NET Core endpoints and configures dependency injection.

---

## Prompt Engineering vs Loop Engineering

### Prompt Engineering

A normal prompt-based application usually performs one model call:

```text
User
  ↓
Prompt
  ↓
LLM
  ↓
Answer
```

Example:

```csharp
var result = await chatModel.ChatAsync(
    "Create a C# ShoppingCart class.");
```

This works well for questions such as:

```text
Explain dependency injection in C#.
```

### Loop Engineering

Loop Engineering focuses on completing a goal through repeated execution and verification.

```text
Goal
 ↓
Agent
 ↓
Result
 ↓
Verifier
 ↓
Success?
 ├─ Yes -> Done
 └─ No
      ↓
   Feedback
      ↓
   Agent retries
```

For example:

```text
Create a C# Web API.
Make sure it compiles.
Add tests.
Fix errors until all tests pass.
```

The loop may perform:

```text
Generate code
    ↓
dotnet build
    ↓
Build failed
    ↓
Send compiler errors to agent
    ↓
Modify code
    ↓
dotnet build
    ↓
Build passed
    ↓
dotnet test
    ↓
Tests failed
    ↓
Send failures to agent
    ↓
Modify code
    ↓
dotnet test
    ↓
PASS
```

---

## Requirements

Install:

- .NET SDK
- Ollama
- an Ollama-compatible local model
- Visual Studio, Rider, or VS Code

Check .NET:

```bash
dotnet --version
```

Check Ollama:

```bash
ollama --version
```

---

## Install an Ollama Model

Example:

```bash
ollama pull qwen3:8b
```

Run it manually:

```bash
ollama run qwen3:8b
```

Ollama normally exposes its local API at:

```text
http://localhost:11434
```

---

## Create the Solution

```bash
mkdir LoopEngineering
cd LoopEngineering

dotnet new sln -n LoopEngineering

dotnet new webapi -n LoopEngineering.Api
dotnet new classlib -n LoopEngineering.Core
dotnet new classlib -n LoopEngineering.Infrastructure
dotnet new xunit -n LoopEngineering.Tests
```

Add projects to the solution:

```bash
dotnet sln add LoopEngineering.Api
dotnet sln add LoopEngineering.Core
dotnet sln add LoopEngineering.Infrastructure
dotnet sln add LoopEngineering.Tests
```

---

## Project References

Infrastructure depends on Core because it implements Core abstractions:

```bash
dotnet add LoopEngineering.Infrastructure reference LoopEngineering.Core
```

API depends on Core:

```bash
dotnet add LoopEngineering.Api reference LoopEngineering.Core
```

API also depends on Infrastructure because it registers the concrete implementations:

```bash
dotnet add LoopEngineering.Api reference LoopEngineering.Infrastructure
```

Tests can reference Core:

```bash
dotnet add LoopEngineering.Tests reference LoopEngineering.Core
```

The dependency direction is therefore:

```text
Api
├── Core
└── Infrastructure
      └── Core

Tests
└── Core
```

---

## Chat Model Abstraction

Create:

```text
LoopEngineering.Core/Abstractions/IChatModel.cs
```

```csharp
namespace LoopEngineering.Core.Abstractions;

public interface IChatModel
{
    Task<string> ChatAsync(
        string prompt,
        CancellationToken cancellationToken = default);
}
```

The Core project now knows that a chat model exists without knowing whether the implementation uses:

- Ollama
- OpenAI
- another local model
- a mock implementation for tests

---

## Ollama Implementation

Create:

```text
LoopEngineering.Infrastructure/Ollama/OllamaChatModel.cs
```

```csharp
using System.Net.Http.Json;
using LoopEngineering.Core.Abstractions;

namespace LoopEngineering.Infrastructure.Ollama;

public class OllamaChatModel : IChatModel
{
    private readonly HttpClient _httpClient;

    public OllamaChatModel(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> ChatAsync(
        string prompt,
        CancellationToken cancellationToken = default)
    {
        var request = new OllamaChatRequest
        {
            Model = "qwen3:8b",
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

        var response = await _httpClient.PostAsJsonAsync(
            "/api/chat",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var result =
            await response.Content.ReadFromJsonAsync<OllamaChatResponse>(
                cancellationToken);

        return result?.Message?.Content ?? string.Empty;
    }
}
```

---

## Dependency Injection

Register Ollama in:

```text
LoopEngineering.Api/Program.cs
```

```csharp
using LoopEngineering.Core.Abstractions;
using LoopEngineering.Infrastructure.Ollama;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient<IChatModel, OllamaChatModel>(client =>
{
    client.BaseAddress = new Uri("http://localhost:11434");
});

var app = builder.Build();

app.Run();
```

---

## Normal Prompt Endpoint

A simple prompt endpoint performs one LLM call.

```csharp
app.MapPost("/ask", async (
    AskRequest request,
    IChatModel model) =>
{
    var answer = await model.ChatAsync(request.Prompt);

    return Results.Ok(new
    {
        answer
    });
});

public record AskRequest(string Prompt);
```

Flow:

```text
POST /ask
    ↓
IChatModel
    ↓
Ollama
    ↓
Answer
```

---

## Basic Loop Engine

Create:

```text
LoopEngineering.Core/Loops/LoopEngine.cs
```

A simplified version:

```csharp
using LoopEngineering.Core.Abstractions;

namespace LoopEngineering.Core.Loops;

public class LoopEngine
{
    private readonly IChatModel _chatModel;

    public LoopEngine(IChatModel chatModel)
    {
        _chatModel = chatModel;
    }

    public async Task<string> RunAsync(
        string goal,
        int maxIterations = 5)
    {
        var currentResult = string.Empty;
        var feedback = string.Empty;

        for (var iteration = 1;
             iteration <= maxIterations;
             iteration++)
        {
            var prompt = $"""
                You are a senior C# developer.

                GOAL:
                {goal}

                CURRENT RESULT:
                {currentResult}

                FEEDBACK:
                {feedback}

                Produce an improved solution.
                """;

            currentResult =
                await _chatModel.ChatAsync(prompt);

            var reviewPrompt = $"""
                Review this solution.

                GOAL:
                {goal}

                SOLUTION:
                {currentResult}

                Return exactly:

                PASS

                or:

                FAIL: <reason>
                """;

            var review =
                await _chatModel.ChatAsync(reviewPrompt);

            if (review.Trim().StartsWith(
                    "PASS",
                    StringComparison.OrdinalIgnoreCase))
            {
                return currentResult;
            }

            feedback = review;
        }

        return currentResult;
    }
}
```

Register it:

```csharp
builder.Services.AddScoped<LoopEngine>();
```

---

## Loop Endpoint

```csharp
app.MapPost("/loop", async (
    LoopRequest request,
    LoopEngine loop) =>
{
    var result = await loop.RunAsync(
        request.Goal,
        request.MaxIterations);

    return Results.Ok(new
    {
        result
    });
});

public record LoopRequest(
    string Goal,
    int MaxIterations = 5);
```

The difference is now visible:

```text
POST /ask
    ↓
one model call
    ↓
answer


POST /loop
    ↓
generate
    ↓
review
    ↓
feedback
    ↓
retry
    ↓
done
```

---

## Why LLM-Only Verification Is Not Enough

A loop becomes much more useful when verification is deterministic.

Instead of asking the model:

```text
Does this C# project compile?
```

actually run:

```bash
dotnet build
```

Instead of asking:

```text
Do the tests pass?
```

actually run:

```bash
dotnet test
```

A stronger engineering loop becomes:

```text
Agent writes code
      ↓
dotnet build
      ↓
Failed?
 ├─ Yes -> compiler output -> Agent
 └─ No
      ↓
dotnet test
      ↓
Failed?
 ├─ Yes -> test output -> Agent
 └─ No
      ↓
DONE
```

---

## Planned Tool Abstractions

Eventually the Core project can define tools such as:

```text
Tools/
├── IReadFileTool.cs
├── IWriteFileTool.cs
├── IBuildTool.cs
└── ITestTool.cs
```

Infrastructure implements them:

```text
Infrastructure/
├── FileSystem/
│   ├── ReadFileTool.cs
│   └── WriteFileTool.cs
│
└── ProcessExecution/
    ├── DotNetBuildTool.cs
    └── DotNetTestTool.cs
```

This allows an agent to work with a real project instead of only producing text.

---

## Target Loop Architecture

The final system should look roughly like:

```text
                    User Goal
                        │
                        ▼
                  ┌───────────┐
                  │ LoopEngine│
                  └─────┬─────┘
                        │
                        ▼
                  ┌───────────┐
                  │   Agent   │
                  └─────┬─────┘
                        │
              ┌─────────┴─────────┐
              ▼                   ▼
        ┌───────────┐       ┌───────────┐
        │   Ollama  │       │   Tools   │
        └───────────┘       ├───────────┤
                            │ Read File │
                            │ Write File│
                            │ Build     │
                            │ Test      │
                            └─────┬─────┘
                                  │
                                  ▼
                            ┌───────────┐
                            │ Verifier  │
                            └─────┬─────┘
                                  │
                      ┌───────────┴───────────┐
                      │                       │
                    PASS                    FAIL
                      │                       │
                      ▼                       ▼
                    DONE                  Feedback
                                              │
                                              └──> next iteration
```

---

## Learning Roadmap

### Stage 1 — C# and ASP.NET Core

Learn:

- classes and interfaces
- records
- dependency injection
- `async` / `await`
- `HttpClient`
- JSON serialization
- Minimal APIs

### Stage 2 — Ollama

Learn:

- `/api/chat`
- messages
- system prompts
- model configuration
- structured output
- tool calling

### Stage 3 — Agent Design

Learn:

- agent state
- goals
- actions
- observations
- tools
- verification

### Stage 4 — Loop Engineering

Implement:

```text
Generate -> Verify -> Improve
```

then:

```text
Plan -> Execute -> Observe -> Adjust
```

and eventually:

```text
Inspect project
      ↓
Select task
      ↓
Modify files
      ↓
Build
      ↓
Test
      ↓
Analyze errors
      ↓
Retry
      ↓
Complete goal
```

---

## Key Principle

Prompt Engineering asks:

```text
How do I write a better instruction?
```

Loop Engineering asks:

```text
How do I design a system that keeps working
until measurable acceptance criteria are satisfied?
```

For simple questions, both systems may return almost identical answers.

Loop Engineering becomes valuable when the task requires:

- multiple steps
- state
- retries
- tools
- external verification
- error correction
- explicit stopping conditions

The most important loop in this project will eventually be:

```csharp
while (!verified && iteration < maxIterations)
{
    var result =
        await agent.ExecuteAsync(state);

    var verification =
        await verifier.VerifyAsync(result);

    state = UpdateState(
        state,
        result,
        verification);

    verified = verification.Success;

    iteration++;
}
```

---

## Next Milestone

The next useful feature is a real build verifier:

```text
Infrastructure/
└── ProcessExecution/
    └── DotNetBuildTool.cs
```

It should execute:

```bash
dotnet build
```

and return:

```csharp
public record BuildResult(
    bool Success,
    int ExitCode,
    string StandardOutput,
    string StandardError);
```

That is the point where the project begins to demonstrate the practical advantage of Loop Engineering over a normal prompt-only application.
