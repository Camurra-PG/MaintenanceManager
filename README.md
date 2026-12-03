# Maintenance Manager

![Build](https://github.com/Camurra-PG/MaintenanceManager/actions/workflows/build.yml/badge.svg)

A small web application for managing industrial machines and their maintenance work orders, built with **ASP.NET Core**, **Entity Framework Core** and **SQLite**.

Each work order follows a defined lifecycle implemented as a **state machine**: invalid status changes are rejected by the domain model and returned as `409 Conflict` by the REST API.

![Screenshot](docs/screenshot.png)

## Features

- Manage machines (create, list, delete)
- Create work orders with title, description and priority
- Move work orders through their lifecycle: start, complete, cancel
- Filter work orders by status
- Business rule: machines with open work orders cannot be deleted
- REST API with proper HTTP status codes (200, 201, 204, 400, 404, 409)
- Simple web interface consuming the same REST API
- Unit tests for the domain logic

## Work order lifecycle

```mermaid
stateDiagram-v2
    [*] --> Open
    Open --> InProgress: start
    Open --> Cancelled: cancel
    InProgress --> Completed: complete
    InProgress --> Cancelled: cancel
    Completed --> [*]
    Cancelled --> [*]
```

The allowed transitions are defined in a transition table inside the `WorkOrder` class. The status can only be changed through the methods `Start()`, `Complete()` and `Cancel()`, which throw an `InvalidStatusTransitionException` for invalid transitions.

## Architecture

```mermaid
flowchart LR
    UI["Web UI<br/>wwwroot/index.html"] -->|HTTP / JSON| API["MaintenanceManager.Api<br/>REST controllers"]
    API --> Core["MaintenanceManager.Core<br/>Domain model and state machine"]
    API --> DB[("SQLite<br/>via EF Core")]
    Tests["MaintenanceManager.Tests<br/>xUnit"] --> Core
```

| Project | Responsibility |
|---|---|
| `MaintenanceManager.Core` | Domain model (`Machine`, `WorkOrder`), state machine and validation. No dependencies on web or database. |
| `MaintenanceManager.Api` | REST controllers, database access with EF Core, web interface |
| `MaintenanceManager.Tests` | Unit tests for the domain logic |

Keeping the business logic in a separate project makes it independent of the web and database layer and easy to test.

## REST API

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/machines` | List all machines |
| `GET` | `/api/machines/{id}` | Get a machine |
| `POST` | `/api/machines` | Create a machine |
| `DELETE` | `/api/machines/{id}` | Delete a machine (only without open work orders) |
| `GET` | `/api/workorders?status=Open` | List work orders, optionally filtered by status |
| `GET` | `/api/workorders/{id}` | Get a work order |
| `POST` | `/api/workorders` | Create a work order |
| `POST` | `/api/workorders/{id}/start` | Start a work order |
| `POST` | `/api/workorders/{id}/complete` | Complete a work order |
| `POST` | `/api/workorders/{id}/cancel` | Cancel a work order |

Example requests are included in [`MaintenanceManager.Api.http`](MaintenanceManager.Api/MaintenanceManager.Api.http).

## Getting started

**Requirements:** [.NET 10 SDK](https://dotnet.microsoft.com/download)

```bash
git clone https://github.com/Camurra-PG/MaintenanceManager.git
cd MaintenanceManager
dotnet run --project MaintenanceManager.Api
```

Then open http://localhost:5244 in your browser. The SQLite database is created automatically on first start.

## Running the tests

```bash
dotnet test
```

## Tech stack

- C# / .NET 10
- ASP.NET Core Web API
- Entity Framework Core with SQLite
- xUnit
- HTML, CSS and JavaScript (no framework)
- GitHub Actions for continuous integration

## Notes

This project was created as a learning and portfolio project. AI-assisted tools were used during development.
