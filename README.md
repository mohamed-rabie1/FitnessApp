# FitnessApp Microservices

This repository is scaffolded for an ASP.NET Core 8 fitness platform using microservices, CQRS, vertical slicing, SQL Server, caching, and RabbitMQ-style integration events.

## Services

- Authentication Service: `src/Services/Authentication/FitnessApp.Authentication.Api`
- User Profile Service: `src/Services/UserProfile/FitnessApp.UserProfile.Api`
- Fitness Calculation Engine: `src/Services/FitnessCalculation/FitnessApp.FitnessCalculation.Api`
- Workout Service: `src/Services/Workout/FitnessApp.Workout.Api`
- Nutrition Service: `src/Services/Nutrition/FitnessApp.Nutrition.Api`
- Smart Coach Service: `src/Services/SmartCoach/FitnessApp.SmartCoach.Api`
- Progress Tracking Service: `src/Services/ProgressTracking/FitnessApp.ProgressTracking.Api`
- Subscription & Billing Service: `src/Services/SubscriptionBilling/FitnessApp.SubscriptionBilling.Api`
- Notification Service: `src/Services/Notification/FitnessApp.Notification.Api`

## Architecture

Each service is independent and owns its API startup, dependency registration, feature folders, endpoint mapping, commands, queries, handlers, persistence, cache usage, and integration events.

The current scaffold includes:

- `FitnessApp.Shared.Cqrs`: command/query contracts.
- `FitnessApp.Shared.Caching`: cache port with an in-memory development implementation.
- `FitnessApp.Shared.Messaging`: message bus port with a no-op development implementation.
- `FitnessApp.Shared.Data`: unit-of-work port for future SQL Server persistence.
- One sample vertical slice per service under `Features`.

## Template endpoints

Every service has:

- `GET /health`
- `GET /api/{service-route}/service-info`
- `POST /api/{service-route}/template-command`

The template command shows the intended flow: endpoint -> command handler -> cache -> integration event publish.

## Next steps

When domains and features are defined, add each feature as its own vertical slice:

```text
Features/
  FeatureName/
    CommandOrQuery.cs
    Endpoint.cs
    Validator.cs
    Models.cs
```

Concrete infrastructure can then be added per service:

- SQL Server: EF Core `DbContext`, migrations, repositories only where useful.
- Caching: replace the in-memory cache with distributed cache or Redis.
- RabbitMQ: replace `NoOpMessageBus` with a RabbitMQ publisher/consumer adapter.
