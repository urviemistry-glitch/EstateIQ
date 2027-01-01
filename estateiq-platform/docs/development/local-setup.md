# Local setup

## Prerequisites

- .NET 10 SDK (`dotnet --version` should report a 10.x SDK)
- Node.js 22.22.3 and npm 10.9.8 (or a compatible Node 22 release)
- Docker with the Compose v2 plugin
- A shell capable of exporting environment variables

From the repository root, enter the monorepo:

```bash
cd estateiq-platform
```

## 1. Start PostgreSQL and Redis

Create a local environment file and fill in its empty values:

```bash
cp .env.example .env
```

Use a unique local password and keep `.env` out of Git. Then start both services and wait for their health checks:

```bash
docker compose up -d --wait
docker compose ps
```

To use the separate development example instead, copy `infrastructure/.env.development.example`, set its password, and pass it explicitly:

```bash
docker compose --env-file infrastructure/.env.development.example up -d --wait
```

The named volumes `postgres_data` and `redis_data` preserve data across container restarts. Stop services with `docker compose down`; add `--volumes` only when you intentionally want to delete the data.

## 2. Configure the API connection string

The API reads `PostgreSql__ConnectionString`; it does not contain a committed password. After loading the local `POSTGRES_*` values into the shell, construct the variable without committing it:

```bash
set -a
. ./.env
set +a
export PostgreSql__ConnectionString="Host=localhost;Port=${POSTGRES_PORT};Database=${POSTGRES_DB};Username=${POSTGRES_USER};Password=${POSTGRES_PASSWORD}"
```

If your password contains shell-special characters, set `PostgreSql__ConnectionString` through your local secret-management process instead of sourcing the file.

## 3. Restore, build, and test the backend

```bash
cd backend
dotnet restore EstateIQ.sln
dotnet build EstateIQ.sln --configuration Release --no-restore
dotnet test EstateIQ.sln --configuration Release --no-build
```

The integration factory uses a test database-port double. To verify a real PostgreSQL health check, start the API with the environment variable above and call the endpoints below.

Run the API:

```bash
dotnet run --project src/EstateIQ.Api --launch-profile EstateIQ.Api
```

The launch profile uses the Development environment and listens on port 5000. Swagger is available at `http://localhost:5000/swagger` in Development.

Check the infrastructure endpoints:

```bash
curl http://localhost:5000/health
curl http://localhost:5000/health/ready
curl http://localhost:5000/api/v1/platform
```

A healthy database produces HTTP 200 for both health endpoints. If PostgreSQL is stopped or unreachable, the health endpoints return an unhealthy response as intended.

The worker host can be started with the same connection-string environment variable:

```bash
dotnet run --project src/EstateIQ.Worker
```

No background jobs are registered in Phase 0.

## 4. Install and run the frontend

From `estateiq-platform/frontend/`:

```bash
npm ci
npm run lint
npm run format:check
npm run test:ci
npm run build:prod
npm start
```

Open `http://localhost:4200`. The Angular dev server proxies relative `/api` requests to `http://localhost:5000`; the browser does not call a hardcoded backend host. For a deployed environment, provide the same-origin `/api` route or update `src/environments` through the deployment configuration.

## 5. Optional database extensions

Phase 0 does not enable PostGIS or pgvector. Read `infrastructure/postgres/init/README.md` before adding an initialization script or changing the PostgreSQL image. pgvector requires an image that includes the extension.

## Troubleshooting

- **`PostgreSql:ConnectionString must be configured`**: export `PostgreSql__ConnectionString` before starting either host.
- **Health checks remain unhealthy**: confirm `docker compose ps` shows healthy PostgreSQL and check the API logs for connection errors.
- **Frontend API requests fail**: confirm the API is running on port 5000 and that `proxy.conf.json` points to the correct local target.
- **Docker Compose cannot interpolate variables**: ensure the required `POSTGRES_DB`, `POSTGRES_USER`, and `POSTGRES_PASSWORD` values are present in the selected environment file or shell.
