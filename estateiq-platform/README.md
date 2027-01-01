# EstateIQ platform

EstateIQ Phase 0 establishes the foundation for an enterprise-grade, AI-powered real-estate SaaS. This phase deliberately contains no authentication, tenant management, property CRUD, AI features, microservices, or Kubernetes.

## Architecture

The backend is a .NET 10 ASP.NET Core solution using Clean Architecture and a modular-monolith boundary:

- `EstateIQ.Domain`: domain invariants and exceptions, with no project dependencies.
- `EstateIQ.Application`: application ports; references Domain only.
- `EstateIQ.Infrastructure`: EF Core, Npgsql, and health-check adapters.
- `EstateIQ.Api`: API composition root, versioned status endpoint, OpenAPI, CORS, structured logging, exception handling, and health checks.
- `EstateIQ.Worker`: host for future background workflows.
- `EstateIQ.Tests.Unit` and `EstateIQ.Tests.Integration`: focused quality gates.

The frontend is an Angular 22 standalone application with strict TypeScript, Signals, RxJS, reactive-forms support, HttpClient, functional interceptors, lazy-loaded features, and a responsive shell. It currently reads only infrastructure platform status.

## Repository layout

```text
estateiq-platform/
├── backend/                 # .NET solution and tests
├── frontend/                # Angular application and quality tools
├── infrastructure/          # Compose environment examples and PostgreSQL init notes
├── docs/                    # Architecture, ADR, and local setup
├── tests/                   # Test-layer guide
├── .github/workflows/       # Workflow layout note; executable CI is at repository root
├── docker-compose.yml       # PostgreSQL and Redis
├── .env.example             # Safe, empty credential template
└── .gitignore
```

GitHub Actions only discovers workflows in the repository-root `.github/workflows/` directory. The executable workflow is `.github/workflows/estateiq-platform.yml` at the repository root.

## Technology versions

- .NET 10 LTS (`net10.0`)
- Angular 22.3.4, Angular CLI/build 22.3.2
- TypeScript 6.0.3, RxJS 7.8.x, zone.js 0.16.x
- Node.js 22.22.3 and npm 10.9.8
- PostgreSQL 17 and Redis 7 containers
- xUnit, Vitest, ESLint, and Prettier

Exact frontend dependency resolution is recorded in `frontend/package-lock.json`.

## Quick start

1. Install the .NET 10 SDK, Node.js 22.22.3, npm, and Docker Compose v2.
2. Copy `.env.example` to `.env` and supply local PostgreSQL values.
3. Start data services with `docker compose up -d --wait`.
4. Configure `PostgreSql__ConnectionString` from those values.
5. Follow [the local setup guide](docs/development/local-setup.md) for backend and frontend commands.

## Verification commands

```bash
# Backend, from backend/
dotnet restore EstateIQ.sln
dotnet build EstateIQ.sln --configuration Release --no-restore
dotnet test EstateIQ.sln --configuration Release --no-build

# Frontend, from frontend/
npm ci
npm run lint
npm run format:check
npm run test:ci
npm run build:prod

# Data services, from the monorepo root
docker compose up -d --wait
docker compose ps
```

See [architecture overview](docs/architecture/overview.md), [dependency rules](docs/architecture/dependency-rules.md), and [ADR 0001](docs/adr/0001-modular-monolith.md) for design decisions.
