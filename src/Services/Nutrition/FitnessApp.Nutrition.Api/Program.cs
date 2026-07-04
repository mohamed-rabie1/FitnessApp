using FitnessApp.Nutrition.Api;
using FitnessApp.Nutrition.Api.Features.ServiceInfo;
using FitnessApp.Nutrition.Api.Features.TemplateCommand;
using FitnessApp.Shared.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddFitnessAppBuildingBlocks();
builder.Services.AddNutritionModule(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.MapGet("/", () => Results.Redirect("/health"));
app.MapGet("/health", () => Results.Ok(new { service = "Nutrition Service", status = "Healthy" }));
app.MapGetServiceInfoEndpoint();
app.MapCreateTemplateCommandEndpoint();

app.Run();
