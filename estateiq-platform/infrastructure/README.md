# Infrastructure

`docker-compose.yml` at the monorepo root starts PostgreSQL and Redis with persistent named volumes and health checks.

```bash
cp .env.example .env
# Edit .env with local values, then from estateiq-platform:
docker compose up -d --wait
docker compose ps
```

For a separate development environment file:

```bash
# Copy infrastructure/.env.development.example, set its password, and use:
docker compose --env-file infrastructure/.env.development.example up -d --wait
```

PostgreSQL credentials are required through environment interpolation; no password is stored in the repository. Redis is intended for local development and should not be exposed publicly without authentication and network controls.

The PostgreSQL init directory is mounted read-only. Phase 0 does not install PostGIS or pgvector; see `postgres/init/README.md` before adding either extension.
