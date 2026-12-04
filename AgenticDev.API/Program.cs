using AgenticDev.API.Agents;
using AgenticDev.API.Data;
using AgenticDev.API.Interfaces;
using AgenticDev.API.Services;
using AgenticDev.API.Services.Queue;
using AgenticDev.API.Services.Workers;
using Microsoft.Agents.AI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using OllamaSharp;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddDbContext<AgenticDevDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSingleton<IAiTaskQueue, AiTaskQueue>();
builder.Services.AddScoped<IAiTaskService, AiTaskService>();
builder.Services.AddScoped<IAgentOrchestrator, AgentOrchestrator>();
builder.Services.AddHostedService<AiTaskWorker>();
builder.Services.AddScoped<IPlannerAgent, PlannerAgent>();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

builder.Services.AddSingleton<IChatClient>(_ =>
{
    return new OllamaApiClient(
        new Uri("http://localhost:11434"),
        "qwen2.5-coder:7b");
});

builder.Services.AddSingleton<AIAgent>(sp =>
{
    var chatClient = sp.GetRequiredService<IChatClient>();
    return chatClient.AsAIAgent(
        name: "Planner",
        instructions: PlannerInstruction.SystemPrompt
    );
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


app.MapControllers();

app.Run();

