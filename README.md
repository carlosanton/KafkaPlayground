# Kafka Playground

A hands-on .NET 10 project for exploring event-driven order processing with Apache Kafka. The goal is to make partition assignment, recovery and delivery guarantees observable through repeatable experiments.

## Current milestone · Project skeleton

| Service | Entry point | Local model |
| --- | --- | --- |
| Orders | ASP.NET Core API | Order and order lines |
| Inventory | Generic Host worker | Stock per product |
| Notifications | Generic Host worker | Notification recipient and status |

Each service owns its domain, application DTOs and infrastructure project. See the [dependency diagram](docs/architecture/README.md).

## Run locally

Install [the .NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) for your platform (Arm64 on Apple Silicon) and Git. Run from the repository root with NuGet access.

```sh
dotnet restore KafkaPlayground.sln
dotnet build KafkaPlayground.sln --no-restore
dotnet test KafkaPlayground.sln --no-build
```

Start each host in its own terminal. Stop with Ctrl+C.

```sh
dotnet run --project src/Orders/Orders.Api -- --urls http://localhost:5050
dotnet run --project src/Inventory/Inventory.Worker
dotnet run --project src/Notifications/Notifications.Worker
```

Check the startup logs. A request to `http://localhost:5050/` returns 404 because routes are still undefined. Both workers wait for shutdown. The three MSTest projects check model construction. Kafka, storage and messaging experiments are planned for later milestones.

## Course notes

[Roadmap](ROADMAP.md) · [Progress](PROGRESS.md) · [Lessons](docs/lessons/) · [Architecture decisions](docs/decisions/)

