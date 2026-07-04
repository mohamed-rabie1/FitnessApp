using FitnessApp.Shared.Extensions;
using FitnessApp.SubscriptionBilling.Api;
using FitnessApp.SubscriptionBilling.Api.Features.ServiceInfo;
using FitnessApp.SubscriptionBilling.Api.Features.TemplateCommand;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddFitnessAppBuildingBlocks();
builder.Services.AddSubscriptionBillingModule(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.MapGet("/", () => Results.Redirect("/health"));
app.MapGet("/health", () => Results.Ok(new { service = "Subscription & Billing Service", status = "Healthy" }));
app.MapGetServiceInfoEndpoint();
app.MapCreateTemplateCommandEndpoint();

app.Run();
