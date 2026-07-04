using FitnessApp.Authentication.Api;
using FitnessApp.Authentication.Api.Features.ServiceInfo;
using FitnessApp.Authentication.Api.Features.TemplateCommand;
using FitnessApp.Shared.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddFitnessAppBuildingBlocks();
builder.Services.AddAuthenticationModule(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.MapGet("/", () => Results.Redirect("/health"));
app.MapGet("/health", () => Results.Ok(new { service = "Authentication Service", status = "Healthy" }));
app.MapGetServiceInfoEndpoint();
app.MapCreateTemplateCommandEndpoint();

app.Run();
