# Architecture overview

## Purpose

EstateIQ Phase 0 establishes a production-oriented foundation for a modular monolith. It does not implement real-estate business capabilities. The initial endpoint describes platform status only.

## Backend layers

| Project | Responsibility | Allowed project references |
| --- | --- | --- |
| `EstateIQ.Domain` | Domain exceptions and future domain invariants | None |
| `EstateIQ.Application` | Application ports and future use-case orchestration | `EstateIQ.Domain` |
| `EstateIQ.Infrastructure` | EF Core/Npgsql persistence and health-check adapters | `EstateIQ.Application`, `EstateIQ.Domain` |
| `EstateIQ.Api` | HTTP host and composition root | Application, Domain, Infrastructure |
| `EstateIQ.Worker` | Future background-workflow host | Application, Domain, Infrastructure |

The API registers infrastructure services, CORS, API versioning, OpenAPI, Serilog, exception handling, controllers, and health checks. The worker uses the same infrastructure registration point for future asynchronous workflows; no worker jobs are implemented yet.

## Request and health flow

1. A request enters `EstateIQ.Api`.
2. Global exception handling converts domain violations to problem details and hides unexpected exception details.
3. The versioned platform endpoint returns `GET /api/v1/platform`.
4. `/health` evaluates all registered checks; `/health/ready` evaluates checks tagged `ready`.
5. The PostgreSQL check uses the application `IDatabaseConnection` port. Its infrastructure implementation creates a short-lived scope and calls EF Core's asynchronous connection check.

OpenAPI is available in the Development environment at `/swagger`. API version 1 uses the URL segment `/api/v1`.

## Frontend flow

The Angular shell contains a responsive header, sidebar, and main content area. Routes lazy-load the platform feature. The feature uses Signals for view state, HttpClient with functional interceptors for requests, and RxJS for the request stream. Browser requests use relative `/api` URLs; the Angular development proxy forwards them to the API.

## Future module boundaries

Later phases can add feature modules beneath Application and Domain while keeping persistence and external integrations in Infrastructure. Authentication, tenancy, property management, CRM, and AI capabilities are intentionally outside Phase 0. PostgreSQL is the selected provider; PostGIS and pgvector remain opt-in future extensions rather than Phase 0 dependencies.
