using FitnessApp.ProgressTracking.Api;
using FitnessApp.ProgressTracking.Api.Features.ServiceInfo;
using FitnessApp.ProgressTracking.Api.Features.TemplateCommand;
using FitnessApp.Shared.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddFitnessAppBuildingBlocks();
builder.Services.AddProgressTrackingModule(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.MapGet("/", () => Results.Redirect("/health"));
app.MapGet("/health", () => Results.Ok(new { service = "Progress Tracking Service", status = "Healthy" }));
app.MapGetServiceInfoEndpoint();
app.MapCreateTemplateCommandEndpoint();

app.Run();
