---
description: Project Overview
trigger: always_on
---


# Confirmit.CatiInterviewer.Api — Purpose, Functionality, and High-level Structure

## Purpose
- **CATI Interviewer HTTP API**: Serves the interviewer console and related workflows for CATI operations (login, state, commands, surveys, interview lists, history, IVR, telephony).
- **Workflow orchestration**: Bridges HTTP requests to a domain state machine (WorkflowEngine), driving call flows, transfers, IVR, timing, and history via events and reducers.
- **Integrations**: Connects to dialer, configuration, survey links, respondents, RabbitMQ, and SQL Server, with metrics and tracing for observability.

## What it does
- **Bootstraps an ASP.NET Core host** with Serilog, environment/secret configuration, Confirmit web host defaults, and service URI resolution (`Program.cs`).
- **Configures MVC and JSON** with Confirmit defaults, response filters, camelCase, and Newtonsoft.Json options (`Startup.cs`).
- **Secures endpoints** with Confirmit Identity, custom policies, and IP lockdown middleware; issues JWT for interviewer sessions.
- **Exposes core endpoints**:
  - Auth: `POST /consoles/auth`, `POST /consoles/terminate`, `POST /consoles/changepassword`.
  - Console: `GET /consoles/current`, `PUT /consoles/current/command`, intents, events, recent surveys, company logo.
  - Surveys and interviews: `GET /consoles/current/surveyslist`, `GET /consoles/current/surveys/{projectId}/interviewlist`.
- **Coordinates with the WorkflowEngine** through a `DispatcherFactory` to raise domain events and execute state transitions.
- **Publishes messages** to RabbitMQ (batched, heartbeats) and persists timing/history records through domain services.
- **Observability**: Health endpoints, Prometheus metrics (opt-in), OpenTelemetry tracing and Pyroscope profiling (opt-in).

## High-level architecture

### Projects
- **Confirmit.CatiInterviewer.Api**: ASP.NET Core Web API, controllers, services, DAL, providers, logging, metrics, and voice/IVR tooling.
- **Confirmit.CatiInterviewer.WorkflowEngine**: Domain state machine with events, reducers (“controllers”), services, state, commands, and models.
- **Confirmit.CatiInterviewer.WorkflowEngine.xUnitTests**: Unit tests for workflow logic.

### Dependency injection and registrations
- **`StartupExtensionsImpl.cs`** centralizes DI:
  - Refit/Http clients: `IRespondentsServiceClient`, `ISurveyLinksClient`, `ICatiDialerClient`, `IConfigurationClient`, each with optional HTTP client metrics and auth handler.
  - Providers/infra: `ISqlConnectionProvider`, custom log fields, async scope context, `IConfirmitConfigurationService`.
  - Core services: `AuthService`, `PasswordManager`, `JwtTokenService`, `ConsoleStateService`, `NotificationService`, `InterviewListService`, performance metrics, metadata, respondents variables, settings providers (auth, password, interviewing, messaging, toggles, URL overrides).
  - DAL interfaces: companies, persons, tasks, interviews, calls, transfers, messages, surveys, appointments, history, break types, recordings, monitoring, replication/searchable fields, dialers, call center, blacklist, timezone, IVR settings.
  - Workflow engine surface: `DispatcherFactory`, and domain services (`IPersonService`, `IDialerService`, `ISurveyService`, `ILanguageService`, `IInterviewService`, `IHistoryService`, `IRecordingService`, `IEventService`, `IConfigurationService`, `ITelephonyService`, `IActiveDialService`, `ICallCenterService`, `IMessageService`, `ICallTransferService`, `IAudioMonitoringService`, `IIvrService`, `IIvrSettingsService`, `IIvrVariablesProvider`, timing, appointments).
  - State reducer: `IConsoleStateReducer` with a decorator (`ConsoleStateReducerNotificationPublishedDecorator`) to publish notifications via the message broker.
  - Voice/IVR: `IVoiceXmlService`, `IVoiceXmlGenerator`, `ISurveyExtraDataSource`, `IQuestionHiddenHtmlParser`, `IAudioUrlFactory`, `IMachineKeyEncryptor` with configured keys.
  - Messaging: `IRabbitMqConnectionProvider`, `IRabbitMqMessagePublisher`, and services for publish loop and heartbeats.
  - Hosted services:
    - `MessageBrokerPublishService` to bulk-publish RabbitMQ messages.
    - `AwaitableTaskExecutor` used both as task executor and hosted service to coordinate graceful shutdowns.
    - `ApplicationVersionInitializer` writes the running version to the CATI DB on startup.
  - Auth policies:
    - `CatiInterviewerPolicy`: requires authorized interviewer.
    - `TrustedSubsystemPolicy`: requires `api.catiinterviewer.write` scope.
  - Health checks:
    - Liveness: fails if no RabbitMQ publishes for >90s.
    - Readiness: fails if SQL Server connection cannot be established.

### Authentication and authorization
- **JWT issuing** in `ConsolesController.LoginAsync`: validates company/login/password, verifies person, sets a scoped dispatcher, emits `LoginEvent` to the workflow, and returns a token.
- **Policies** enforced via `Authorize` and `Authorize(Policy = "CatiInterviewerPolicy")`.
- **IP lockdown** via `IPLockdownMiddleware`.

### Controllers (API surface)
- **`ConsolesController`**:
  - Login/logout/change password.
  - Get current console state (`GetState`), with token matching against `state.JwtToken`.
  - Execute console commands: `PUT /consoles/current/command` parsing `type`/`etag` via `CommandFactory` and raising domain events.
  - Persist client events batch to domain (`SaveEvents`).
  - List accessible surveys and interview lists per survey (drives `SelectManualSurveyEvent` and calls `InterviewListService`).
  - Read interviewer intents (logout on/off).
  - Return company logo URL and recent surveys for the current call center day.
- Additional controllers in the WorkflowEngine surface console views: active call, connection state, workflow orchestration, preferences, messages, telephony operations, history, times, and event notifiers.

### Workflow and state management (WorkflowEngine)
- **State machine** with `IConsoleStateController` reducers that react to a rich event set and mutate `ConsoleState`.
- **Key reducers**:
  - `InterviewingOperationController`: orchestrates interviewing lifecycle, dialing/redialing, IVR start/submit, call outcome resolution, transfer flows, hangup logic, language changes, appointment updates; raises completion/failure events; maintains telephony connection state.
  - `ConsoleTimesController`: records timestamps and durations for session, delivery, preview, connected, wrap, review, and interview completion.
  - `ConsoleHistoryController`: writes history records on interview completion and break start/end, clears transient telephony timing markers post-completion.
- **Events model** includes dialer notifications (`CallOutcomeEvent`, `AgentStateEvent`, `CallDroppedByRespondentEvent`), IVR (`IvrSubmitEvent`, `CustomIvrInterviewEndEvent`), transfers (`TransferStateEvent`), and internal workflow events (e.g., `CompleteInterviewEvent`, `CommitInterviewStartEvent`).
- **Dispatcher** created via `DispatcherFactory` exposes domain services to reducers and schedules (`IScheduler`) async work with logging/metrics context.

### Telephony and IVR
- **Dialer integration** via `ICatiDialerClient` and domain telephony services (`ITelephonyService`, `IActiveDialService`).
- **IVR flows**:
  - VoiceXML rendering via `IVoiceXmlService`/`IVoiceXmlGenerator`.
  - Custom IVR pipeline detection and branching.
  - Encrypted `Sid` payloads via `IMachineKeyEncryptor`.
  - Transfer initiation from IVR pages and post-IVR completion mapping to ITS/call outcomes.

### Data access (DAL)
- **Dapper- and ADO-based query services**: interview/survey/person/call/transfer/history/monitoring/timezone/etc.

### Messaging
- **RabbitMQ** publisher and connection provider, with:
  - Periodic bulk publishing service.
  - Heartbeat service.
  - Health checks tied to publish activity.
- **Reducer decorator** publishes notifications produced by state changes.

### Metrics, tracing, and health
- **Prometheus** HTTP metrics and health forwarding when enabled (`Confirmit:Metrics:Enabled`).
- **OpenTelemetry tracing** with HTTP and ASP.NET Core instrumentation, OTLP exporter, and Pyroscope span processor; optional RabbitMQ tracing source.
- **Health endpoints**:
  - `/healthz/ready`: readiness (includes SQL connectivity).
  - `/healthz/live`: liveness (includes RabbitMQ publish activity).
  - `/healthz/scope`: scope-restricted check.

### Source tree tour
- **Controllers/**: Web API endpoints (`ConsolesController`) and console-related endpoints (active call, history, workflow, telephony, times).
- **Services/**: Business/domain services (auth, interview/survey, event/history/recording, IVR/VoiceXML, metrics, performance, message broker).
- **DAL/**: Query interfaces and implementations for all interview/survey/telephony data.
- **Providers/**: Settings providers and utilities (auth/password/interviewing/messaging/toggles/URL overrides).
- **Common/** and **Logging/**: Shared types, filters (`ExceptionLoggerFilter`), and log field providers.
- **VoiceXml/**: Rendering/generation utilities and helpers for IVR pages.
- **WorkflowEngine/**:
  - Controllers: reducers for operations (interviewing, dialing, transfers, breaks, lookup).
  - Events: dialer/IVR/transfer/state events.
  - Services: domain wrappers over queries and external clients.
  - State: `ConsoleState`, telephony state, and timing aggregates.
  - Commands: parsed via `CommandFactory` and executed through the dispatcher.

## Key request flows

- **Login** (`ConsolesController.LoginAsync`):
  - Validate company → authenticate person → issue JWT → create dispatcher → load settings → raise `LoginEvent` → return token.
- **Get state**:
  - Check token against `state.JwtToken` → return `ConsoleState` DTO via `ConsoleStateService`.
- **Execute command**:
  - Parse `type` and `etag` → create command (`CommandFactory`) → raise event via dispatcher → return 200 or 409 depending on command result.
- **Fetch interview list**:
  - Raise `SelectManualSurveyEvent` → `InterviewListService` queries replication/system columns, applies filters/randomization/priority → converts times to respondent timezone → returns dynamic column set and row data.
- **Complete interview**:
  - `InterviewingOperationController` emits completion → `ConsoleTimesController` finalizes durations → `ConsoleHistoryController` persists history and clears transient telephony timing.

## Extensibility guidelines
- **Add a new console operation or flow**:
  - Define events/models in WorkflowEngine.
  - Implement/extend an `IConsoleStateController` reducer (e.g., add to `InterviewingOperationController` or create a new operation controller).
  - Register any new services in `StartupExtensionsImpl.cs`.
  - If needed, add API endpoints in the Web API controllers; raise events through `DispatcherFactory`.
- **Add data access**:
  - Create a DAL interface and implementation; register in DI.
  - Consume via a service and expose via controller or reducer as needed.
- **Integrate with external systems**:
  - Add Confirmit client via `AddConfirmitClient<T>()` and attach scopes.
  - Use retry callers and HTTP client metrics where appropriate.

## Operational notes
- **Graceful shutdown**: `AwaitableTaskExecutor` ensures scheduled/running tasks complete before termination.
- **Security**: IP lockdown, policy enforcement, JWT configuration in appsettings; machine key settings for IVR encryption.
- **Base path**: API routes under `api/catiinterviewer`.