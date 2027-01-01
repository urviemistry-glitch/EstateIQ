# PostgreSQL initialization directory

This directory is mounted at `/docker-entrypoint-initdb.d` in the PostgreSQL container. PostgreSQL runs `.sql` files only when a new data volume is initialized.

Phase 0 intentionally enables no extensions. When a later phase needs PostGIS or pgvector:

1. Add a reviewed, versioned SQL initialization script here or in a dedicated migrations process.
2. Use a PostgreSQL image that contains the required extension; the standard `postgres:17-alpine` image does not provide pgvector.
3. Recreate a disposable development volume when testing initialization scripts. Do not run init scripts against an existing production volume expecting them to reapply.

Keep extension enablement explicit and avoid adding both extensions without a concrete requirement.
