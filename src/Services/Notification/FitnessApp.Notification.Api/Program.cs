using FitnessApp.Notification.Api;
using FitnessApp.Notification.Api.Features.ServiceInfo;
using FitnessApp.Notification.Api.Features.TemplateCommand;
using FitnessApp.Shared.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddFitnessAppBuildingBlocks();
builder.Services.AddNotificationModule(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.MapGet("/", () => Results.Redirect("/health"));
app.MapGet("/health", () => Results.Ok(new { service = "Notification Service", status = "Healthy" }));
app.MapGetServiceInfoEndpoint();
app.MapCreateTemplateCommandEndpoint();

app.Run();
