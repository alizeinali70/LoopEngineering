using LoopEngineering.Core.Abstractions;
using LoopEngineering.Core.Context;
using LoopEngineering.Core.Loops;
using LoopEngineering.Core.Models;
using LoopEngineering.Infrastructure.Context;
using LoopEngineering.Infrastructure.Ollama;

var contextFile =
    Path.Combine(
        AppContext.BaseDirectory,
        "Data",
        "Context.txt");


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<ContextQuestionService>();
builder.Services.AddSingleton<IContextService>(
    new TextFileContextService(contextFile));
builder.Services.AddScoped<LoopEngine>();

builder.Services.AddHttpClient<IChatModel, OllamaChatModel>(client =>
{
    //client.BaseAddress = new Uri("http://localhost:11434");
    client.BaseAddress = new Uri("http://ollama.k8s.intern.zollner.de:11434");
});

var app = builder.Build();


app.MapGet("/", () => "Loop Engineering Api is Running!");

//prompt":"Explain SOLID principles in C#.

app.MapPost("/Propmt-Engineering", async (
    AskRequest request,
    IChatModel ollama) =>
{
    var answer = await ollama.ChatAsync(request.Prompt);

    return Results.Ok(new
    {
        answer
    });
});


app.MapPost("/Context-Engineering", async (
    ContextQuestionRequest request,
    ContextQuestionService service) =>
{
    var answer =
        await service.AskAsync(request.Question);

    return Results.Ok(new
    {
        answer
    });
});

//
// "goal":
// "Create a C# ShoppingCart class with AddItem, RemoveItem and CalculateTotal",
// "****Create a C# Web API for employees.It must compile.It must have CRUD endpoints.It must have tests.Fix any errors until all tests pass."
// "maxIterations": 3

app.MapPost("/Loop-Engineering", async (
    LoopRequest request,
    LoopEngine loop) =>
{
    var result = await loop.RunAsync(
        request.Goal,
        request.MaxIterations);

    return Results.Ok(result);
});


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();