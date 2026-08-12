using LoopEngineering.Core.Abstractions;
using LoopEngineering.Core.Loops;
using LoopEngineering.Infrastructure.Ollama;
using LoopEngineering.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient<IChatModel, OllamaChatModel>(client =>
{
    //client.BaseAddress = new Uri("http://localhost:11434");
    client.BaseAddress = new Uri("http://ollama.k8s.intern.zollner.de:11434");
});

builder.Services.AddScoped<LoopEngine>();

var app = builder.Build();


app.MapGet("/", () => "Loop Engineering Api is Running!");

//prompt":"Explain SOLID principles in C#.

app.MapPost("/ask", async (
    AskRequest request,
    IChatModel ollama) =>
{
    var answer = await ollama.ChatAsync(request.Prompt);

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

app.MapPost("/loop", async (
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