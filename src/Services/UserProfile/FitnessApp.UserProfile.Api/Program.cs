using FitnessApp.Shared.Extensions;
using FitnessApp.UserProfile.Api;
using FitnessApp.UserProfile.Api.Features.ServiceInfo;
using FitnessApp.UserProfile.Api.Features.TemplateCommand;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddFitnessAppBuildingBlocks();
builder.Services.AddUserProfileModule(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.MapGet("/", () => Results.Redirect("/health"));
app.MapGet("/health", () => Results.Ok(new { service = "User Profile Service", status = "Healthy" }));
app.MapGetServiceInfoEndpoint();
app.MapCreateTemplateCommandEndpoint();

app.Run();
