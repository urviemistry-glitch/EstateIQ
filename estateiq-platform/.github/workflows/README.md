# Workflow location

GitHub Actions discovers workflow files only in the repository-root `.github/workflows/` directory. The executable workflow is therefore `../../.github/workflows/estateiq-platform.yml` relative to this directory.

Keep one workflow definition at that root location; this directory documents the monorepo workflow layout without duplicating CI configuration.
