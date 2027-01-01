# ADR 0001: Modular monolith with Clean Architecture

- Status: Accepted
- Date: 2027-01-01
- Decision makers: EstateIQ engineering foundation

## Context

EstateIQ needs a maintainable foundation for future authentication, multi-tenancy, property management, CRM, and AI capabilities. The initial team needs clear module boundaries without prematurely operating multiple independently deployed services.

## Decision

Use a single deployable modular monolith. Separate Domain, Application, Infrastructure, API, and Worker projects, with dependency inversion at application ports. Keep business modules out of Phase 0 and add them only when a concrete requirement exists.

## Consequences

- Domain remains independent of framework and application projects.
- Application orchestration depends on Domain and ports, not persistence implementations.
- Infrastructure owns EF Core, Npgsql, and external adapter details.
- API is the HTTP composition root; Worker is reserved for future asynchronous processing.
- A single solution simplifies local development, testing, transactions, and deployment while preserving module boundaries.
- Future extraction of a bounded module can be considered when scaling or deployment requirements justify it.

## Alternatives considered

- **Microservices now:** rejected because Phase 0 has no business modules or operational scaling requirements and would add unnecessary deployment complexity.
- **A single project:** rejected because it would not make layer boundaries explicit enough for a senior-level enterprise foundation.
- **Kubernetes:** rejected; it is not a Phase 0 requirement.

## References

- [Dependency rules](../architecture/dependency-rules.md)
- [Architecture overview](../architecture/overview.md)
