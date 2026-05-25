---
description: Project Overview
trigger: always_on
---

# Confirmit.Cati.Agent — Purpose, Functionality, and High-level Structure

## Purpose
- **Background execution for CATI**: Runs continuous, per-company background tasks for the CATI subsystem (synchronization, quota balancing, alerts, metrics collection, etc.).
- **Message processing**: Subscribes to RabbitMQ topics and drives actions such as company synchronization and reviewer updates.

## What it does
- **Bootstraps a long-running host** with logging, configuration, health checks, and metrics.
- **Waits for CATI availability** before starting workloads (`MultimodeBaseURL` and `CatiSqlServerName` must be present).
- **Starts background tasks per company**, coordinating them via application-level SQL locks to ensure single-ownership execution.
- **Listens to RabbitMQ events** and triggers scoped workers with metrics and contextual logging.
- **Exports Prometheus metrics** about background tasks and message handling.

## High-level architecture

### Host and startup
- Entry point: [src/Confirmit.Cati.Agent/Program.cs]
  - Configures Serilog, runs [ApplicationStartupActions.UpdateDatabase()] (partial hook), resolves URIs, builds and runs the host.
- Host composition: [src/Confirmit.Cati.Agent/AgentHostBuilder.cs]
  - Loads config from `appsettings*.json`, env vars, key-per-file, and command line.
  - Registers logging, health, metrics, and local services via [AddLocalServices(...)].
- DI and registrations: [src/Confirmit.Cati.Agent/AgentHostBuilderExtensionsImpl.cs]
  - Sets thread pool minimums, registers:
    - Domain services (e.g., `ICompanySynchronizationService`, `IQuotaBalancingService`).
    - Data access queries (e.g., `IDatabaseAppLockQueries`, `CompanyQueries`).
    - Background tasks (see below).
    - Message consumers via `AddMessageProcessing<...>()`.
  - Hosted services:
    - [ScopedAgentService<AgentServiceWorker2>]: main orchestrator.
    - [HealthCheckService] and [MetricsService].
    - Optional file watcher services in non-container environments.

### Orchestration and lifecycle
- Main orchestrator: [src/Confirmit.Cati.Agent/AgentServiceWorker2.cs]
  - Waits for CATI availability via `ICatiAvailabilityChecker` ([Domain/Services/CatiAvailabilityChecker.cs]).
  - Starts all background tasks using [BackgroundTasksManager].
  - Blocks indefinitely until cancellation; on shutdown, awaits task completion.
- Background base: [src/Confirmit.Cati.Agent/BackgroundServiceX.cs]
  - Custom `IHostedService` base handling start/stop/cancellation and disposal reliably.

### Background tasks subsystem
- Core abstract base: [src/Confirmit.Cati.Agent/BackgroundTasks/DatabaseBackgroundTask.cs]
  - Manages per-company task loops with:
    - Per-company `CancellationTokenSource` linked to global token.
    - Randomized initial delay to avoid thundering herd.
    - Per-iteration execution under a database lock via [IDatabaseLockManager].
    - Error handling that logs and continues after a sleep.
    - Prometheus metrics via [CatiAgentMetrics.BackgroundTaskStarted(...)].
  - Contract for implementers:
    - `SleepTimeout`, `ResourceName`, `Owner` properties.
    - [DoDatabaseWork(companyId, cancellationToken)] method that does the core work.
- Per-company tasks helper: [src/Confirmit.Cati.Agent/BackgroundTasks/CompanyBackgroundTask.cs]
  - Discovers companies via `ICompanyQueries.GetCatiInstanceIds()`.
  - Starts per-company tasks and listens to [CompanyEvents] to start/stop on company add/remove.
- Task manager: [src/Confirmit.Cati.Agent/BackgroundTasks/BackgroundTasksManager.cs]
  - Starts:
    - “Master” tasks once (e.g., `CompanySynchronizationBackgroundTask`).
    - “Company” tasks for all companies (alerts, quota, etc.), including optional `MetricsLoggerBackgroundTask` when metrics are enabled.
  - Provides [AwaitBackgroundTasks()] to wait on shutdown.

### Database locking
- Lock manager abstraction: [src/Confirmit.Cati.Agent/BackgroundTasks/IDatabaseLockManager.cs]
  - Allows background tasks to request execution “under lock” without binding to SQL specifics (useful for testing).
- Production implementation: [src/Confirmit.Cati.Agent/BackgroundTasks/DatabaseLockManager.cs]
  - Uses [DatabaseLockService] to acquire `sp_getapplock`/`sp_releaseapplock`-based locks per resource/owner/company.

### Message handling (RabbitMQ)
- Handlers directory: [src/Confirmit.Cati.Agent/Handlers/]
- Pattern:
  - `AddMessageProcessing<TMessage, THandler>(...)` wired in `AgentHostBuilderExtensionsImpl`.
  - Handler sets `IConfirmitContextAccessor.ServiceProvider` then delegates to a worker (e.g., [CompanyAddonsChangedWorker]).
  - Metrics for message processing via [CatiAgentMetrics.MessageHandlingStarted(...)].

### Configuration
- [src/Confirmit.Cati.Agent/appsettings.json]
  - `Confirmit:Agent` settings (AgentId, MonitorFolder).
  - `Confirmit:RabbitMQConsumptions` for queue/exchange names.
  - `Confirmit:Metrics` for metrics enablement and port.
- Additional config via environment variables and `/etc/confirmit/secrets` (key-per-file).

### Source tree tour
- [src/Confirmit.Cati.Agent/BackgroundTasks/]: base classes and concrete tasks.
- [src/Confirmit.Cati.Agent/Domain/]:
  - [Services/]: business services and infrastructure services like `SqlConnectionProvider`.
  - [DataAccess/Database/]: query objects wrapping stored procedure or SQL operations.
  - [DataAccess/ApiClients/]: Refit interfaces for external services (Hub, Task System, Feature toggles).
  - [CompanyEvents.cs]: pub/sub for company lifecycle.
- [src/Confirmit.Cati.Agent/Handlers/]: RabbitMQ handlers and their workers.
- `src/Confirmit.Cati.Agent/Infrastructure/Settings/`: settings providers.
- `test/Confirmit.Cati.Agent.xUnitTests/`: unit tests for background task orchestration with stubs and test logger.
- `test/Confirmit.Cati.Agent.xIntegrationTests/`: integration tests (clients/fixtures/models).
