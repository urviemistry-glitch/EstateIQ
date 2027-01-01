# Dependency rules

The solution enforces dependency direction through project references. External framework packages are not solution-layer dependencies; the rules below concern EstateIQ project references.

| From | Allowed EstateIQ references | Forbidden references |
| --- | --- | --- |
| Domain | None | Application, Infrastructure, API, Worker, tests |
| Application | Domain | Infrastructure, API, Worker, tests |
| Infrastructure | Application, Domain | API, Worker, tests |
| API | Application, Domain, Infrastructure | Worker, tests |
| Worker | Application, Domain, Infrastructure | API, tests |
| Tests | Production projects needed by the test | No production project may reference tests |

## Composition and inversion

`EstateIQ.Api` is the HTTP composition root. It selects the infrastructure implementation and registers it through dependency injection. Application code depends on `IDatabaseConnection`, not on EF Core or Npgsql. Infrastructure implements that port and owns the `DbContext`.

The worker is a separate host for future background workflows. It does not reference the API or its controllers. No project references another project in the reverse direction, so there are no circular project dependencies.

## Verification

From `backend/`:

```bash
dotnet list EstateIQ.sln reference
dotnet build EstateIQ.sln --configuration Release
dotnet test tests/EstateIQ.Tests.Unit/EstateIQ.Tests.Unit.csproj --configuration Release
```

The unit suite inspects project files to guard the Domain and Application boundaries without relying on compiler-elided assembly references. A successful solution build is the final check for circular project references.
