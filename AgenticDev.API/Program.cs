using AgenticDev.API.Agents.Developer;
using AgenticDev.API.Agents.Planner;
using AgenticDev.API.Agents.Reviewer;
using AgenticDev.API.Data;
using AgenticDev.API.Interfaces;
using AgenticDev.API.Services;
using AgenticDev.API.Services.AI;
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
builder.Services.AddScoped<IDeveloperAgent, DeveloperAgent>();
builder.Services.AddScoped<IReviewerAgent, ReviewerAgent>();
builder.Services.AddScoped<IProjectFilesService, ProjectFilesService>();
builder.Services.AddScoped<IModelClientFactory, OllamaModelClientFactory>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("Frontend");

app.MapControllers();

app.Run();

