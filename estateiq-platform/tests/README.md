# Tests

- `backend/tests/EstateIQ.Tests.Unit`: architecture-reference and database health-check unit tests.
- `backend/tests/EstateIQ.Tests.Integration`: `WebApplicationFactory` foundation for API startup, health, readiness, and versioned endpoint tests. The factory replaces the database port with a test double so these tests do not require a running database.
- `frontend/src`: Angular/Vitest tests for the shell and platform-status HTTP behavior.

Run the backend suite from `backend/`:

```bash
dotnet test EstateIQ.sln --configuration Release
```

Run the frontend suite from `frontend/`:

```bash
npm run test:ci
```

A real PostgreSQL health check still requires the Compose services and the API connection-string environment variable; the test double is not evidence of a live database connection.
