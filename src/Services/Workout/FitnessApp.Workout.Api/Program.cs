using FitnessApp.Shared.Extensions;
using FitnessApp.Workout.Api;
using FitnessApp.Workout.Api.Features.ServiceInfo;
using FitnessApp.Workout.Api.Features.TemplateCommand;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddFitnessAppBuildingBlocks();
builder.Services.AddWorkoutModule(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.MapGet("/", () => Results.Redirect("/health"));
app.MapGet("/health", () => Results.Ok(new { service = "Workout Service", status = "Healthy" }));
app.MapGetServiceInfoEndpoint();
app.MapCreateTemplateCommandEndpoint();

app.Run();
