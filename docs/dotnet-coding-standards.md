# .NET Coding Standards — Technip Energies
> Conventions for the `tt-training-lab` .NET 10 backend. Speckit agents must follow these rules when generating or editing any backend code.

---

## Project Naming (Client Standard: `TEN.*`)

Current solution (`TEN.Api.slnx`) contains:

```
TEN.Domain              ← Entities, value objects, domain logic
TEN.Application         ← Use cases, CQRS commands/queries, interfaces
TEN.Infrastructure      ← Repos, EF Core, external services
TEN.Api                 ← ASP.NET Core controllers, middleware, Program.cs
```

Additional projects follow the same convention when needed (e.g. `TEN.Infrastructure.SQL`, `TEN.Email`, `TEN.Api.Tests`).

**Rules:**
- All projects are prefixed with `TEN.`
- Solution file: `TEN.Api.slnx`
- Test projects are suffixed with `.Tests`

---

## Architecture (Clean Architecture)

```
TEN.Api → TEN.Application → TEN.Domain
TEN.Infrastructure → TEN.Application (implements its interfaces)
```

- Inner layers never depend on outer layers.
- `TEN.Domain` has zero external dependencies.
- Controllers are thin — all logic lives in `TEN.Application`.

---

## C# Naming

| Element         | Convention            | Example                  |
|-----------------|-----------------------|--------------------------|
| Class           | PascalCase            | `EnergyMeasurementService` |
| Interface       | `I` + PascalCase      | `IEnergyDataService`     |
| Private field   | `_` + camelCase       | `_dbContext`             |
| Async method    | PascalCase + `Async`  | `GetFacilitiesAsync()`   |
| Constant        | PascalCase            | `MaxRetryCount`          |
| Test method     | `Should_Action_When_Condition` | `Should_Return404_When_FacilityNotFound` |

**Avoid:** abbreviations (`Svc`, `Proc`, `Repo`), magic strings/numbers, generic names (`Helper`, `Manager`, `Utils`).

---

## File & Folder Structure

- One class per file, file name matches class name exactly.
- Folder structure mirrors namespace: `TEN.Application/Facilities/Commands/CreateFacility/`

```
TEN.Application/
  Facilities/
    Commands/
      CreateFacility/
        CreateFacilityCommand.cs
        CreateFacilityCommandHandler.cs
        CreateFacilityCommandValidator.cs
    Queries/
      GetFacilities/
        GetFacilitiesQuery.cs
        GetFacilitiesQueryHandler.cs
        FacilityDto.cs
```

---

## Controller Pattern

Controllers are thin — inject `ISender` (MediatR) and delegate immediately to a query or command. No logic in controllers.

```csharp
[HttpGet("facilities")]
public async Task<ActionResult<IEnumerable<Facility>>> GetFacilitiesAsync()
    => Ok(await _sender.Send(new GetFacilitiesQuery()));
```

Adding a new endpoint requires:
1. `Query.cs` + `QueryHandler.cs` in `TEN.Application/<Feature>/Queries/<QueryName>/`
2. A new method on the feature interface in `TEN.Application/<Feature>/Interfaces/`
3. Its implementation in `TEN.Infrastructure`
4. The controller action in `TEN.Api`

---

## Key Rules

- Use `async`/`await` throughout — no `.Result` or `.Wait()`.
- Validate at system boundaries only (controllers, command validators).
- Use named constants or enums — never magic values.
- Methods do one thing, max ~20–30 lines.
