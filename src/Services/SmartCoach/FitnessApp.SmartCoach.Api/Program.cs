using FitnessApp.Shared.Extensions;
using FitnessApp.SmartCoach.Api;
using FitnessApp.SmartCoach.Api.Features.ServiceInfo;
using FitnessApp.SmartCoach.Api.Features.TemplateCommand;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddFitnessAppBuildingBlocks();
builder.Services.AddSmartCoachModule(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.MapGet("/", () => Results.Redirect("/health"));
app.MapGet("/health", () => Results.Ok(new { service = "Smart Coach Service", status = "Healthy" }));
app.MapGetServiceInfoEndpoint();
app.MapCreateTemplateCommandEndpoint();

app.Run();
