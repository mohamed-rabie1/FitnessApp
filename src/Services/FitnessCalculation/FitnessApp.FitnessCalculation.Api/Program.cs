using FitnessApp.FitnessCalculation.Api;
using FitnessApp.FitnessCalculation.Api.Features.ServiceInfo;
using FitnessApp.FitnessCalculation.Api.Features.TemplateCommand;
using FitnessApp.Shared.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddFitnessCalculationModule(builder.Configuration);
builder.Services.AddFitnessAppBuildingBlocks();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.MapGet("/", () => Results.Redirect("/health"));
app.MapGet("/health", () => Results.Ok(new { service = "Fitness Calculation Engine", status = "Healthy" }));
app.MapGetServiceInfoEndpoint();
app.MapCreateTemplateCommandEndpoint();

app.Run();
