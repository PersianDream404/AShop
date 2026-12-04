---
name: aspnetcore-modular-backend
description: Implement backend features in this ASP.NET Core modular monolith using its endpoint, CQRS, repository, API response, and migration conventions.
---

# ASP.NET Core Modular Backend

Use this skill when adding or changing backend features in this repository. Follow existing module boundaries and naming conventions; do not introduce a new architecture for a single feature.

## Module layers

Keep responsibilities in their existing layers:

- `*.Application.Contract`: request/response DTOs, commands, queries, and application-facing contracts.
- `*.Domain`: entities, domain behavior, and domain-owned repository abstractions.
- `*.Application`: command/query handlers and FluentValidation validators.
- `*.Persistence`: EF Core configuration, DbContexts, repository implementations, and module migration registration.
- `*.Presentation`: HTTP endpoints only.

Do not make the Domain project depend on Application or Application.Contract.

## Files and naming

Keep each endpoint, command, query, and handler in its own file. Keep command and query repositories in separate files as well.

Use the module's existing feature folders and names, for example:

```text
<Module>.Application.Contract/
  DTOs/<Feature>/
  UseCase/<Feature>/Commands/Create<Feature>Command.cs
  UseCase/<Feature>/Queries/Get<Feature>Query.cs
  Interface/<Feature>/I<Feature>QueryRepository.cs

<Module>.Application/
  UseCase/<Feature>/Commands/Create<Feature>CommandHandler.cs
  UseCase/<Feature>/Queries/Get<Feature>QueryHandler.cs

<Module>.Domain/
  Entities/<Feature>.cs
  Interface/I<Feature>CommandRepository.cs

<Module>.Persistence/
  Configuration/<Feature>Configuration.cs
  Repositories/<Feature>/<Feature>CommandRepository.cs
  Repositories/<Feature>/<Feature>QueryRepository.cs

<Module>.Presentation/
  Endpoints/<Feature>/Create<Feature>Endpoint.cs
  Endpoints/<Feature>/Get<Feature>Endpoint.cs
```

Adjust names and folders to match the neighboring feature in the same module.

## CQRS

- Define each command as a separate `ICommand<TResponse>` record in Application.Contract.
- Define each query as a separate `IQuery<TResponse>` record in Application.Contract.
- Implement each command with its own `ICommandHandler<TCommand, TResponse>` class.
- Implement each query with its own `IQueryHandler<TQuery, TResponse>` class.
- Return `Ardalis.Result` from handlers and propagate failures; do not convert failures into success-shaped defaults.
- Put FluentValidation validators in separate, clearly named files. Validate request data at the application boundary.

## Endpoints and API responses

- Each endpoint must be in its own file and implement `IEndpoint`.
- Follow the existing pattern: nested `EndPoint : BaseEndpoint, IEndpoint`, map with `MapGet`, `MapPost`, `MapPut`, or `MapDelete`, and apply the module's API tag.
- Send commands and queries through `ICommandBus` and `IQueryBus`; do not call repositories from Presentation.
- Use `BaseEndpoint.Ok(...)`, `BadRequest(...)`, `NotFound(...)`, and `Unauthorized(...)` so responses use the shared `ApiResponse` contract where supported. Do not return `Results.Ok` or `Results.BadRequest` for normal feature responses.
- Use `MessageHelper.Format` with `AppMessages` and `AppEntity` for standard create/edit/delete messages. Return data with `Ok(data)` or `Ok(data, message)` when the caller needs the created or queried DTO.
- Require authorization for user-specific endpoints. Derive the user ID from the authenticated claims; never trust a user ID supplied in the request body or route.
- Check handler result status before returning success. Map missing resources to `NotFound` when the endpoint's established behavior supports it.

## Error handling and Persian messages

- Handle business/domain failures explicitly: return a meaningful Persian message and the appropriate `Ardalis.Result` status/API status for cases such as duplicate data, missing resources, invalid state transitions, or denied operations. Do not report a business failure as success.
- Return Persian messages for request-validation, authorization, and other expected client errors. Keep them user-friendly and consistent with the shared `ApiResponse` contract and existing `AppMessages` conventions.
- Handle persistence failures without exposing database or infrastructure details. Translate known database constraints (for example, a unique-key conflict) into an actionable Persian message; for unexpected database failures, log the exception and return a generic Persian error message.
- Never send raw exception text, SQL, schema/table/column names, connection details, or stack traces to API consumers. Detailed technical diagnostics belong in server-side logs.
- Do not silently swallow exceptions or convert failures into empty/default success responses. Catch exceptions only when they can be handled meaningfully; otherwise let the established centralized error handling process them. Preserve cancellation behavior.
- Reuse existing exception/result-to-API mapping and logging patterns. Add or change centralized handling only when the feature requires it, and keep every error response message shown to clients in Persian.

## Frontend API documentation

- When adding, changing, or removing an API endpoint, update `README-Frontend.md` to match. Document the HTTP method and route, authentication requirements, and any request or response details needed by frontend consumers.

## Repository conventions

- Keep repository interfaces in the layer that owns the contract. Domain-specific command repository contracts belong in Domain.Interface when required by the domain; they should inherit the domain generic `ICommandRepository<TEntity>` without creating a Domain-to-Application dependency.
- Keep query repository contracts under the module's `Application.Contract.Interface` following the existing module pattern.
- Keep command and query repository implementations in separate Persistence files.
- Reuse the module's generic `CommandRepository<TEntity>` or `QueryRepository<TEntity>` where the context type and behavior are compatible. If they are not compatible, add a module-specific generic base in Persistence rather than changing unrelated modules.
- Keep EF Core access and persistence details out of Presentation and handlers.
- Put manual entity-to-DTO projections in a module-specific `Persistence/Mapper` class, preferably as `Expression<Func<TEntity, TDto>>` projections used by query repositories with `Select`; do not construct DTOs inline in repository queries.
- Keep repositories focused on data access and orchestration. Put state changes in Domain entities: use entity methods such as `Active()` and `SoftDelete()` rather than setting `Status` or `Deleted` directly in repositories.
- Put aggregate updates in aggregate-root methods such as `UpdateFrom(...)`; these methods should update scalar state and coordinate child soft-deletion/replacement. Repositories should load the aggregate, call its domain method, and save changes rather than copying fields or mutating child state themselves.

## File references

- Whenever an entity or API contract stores an uploaded file or image, use the shared `SharedKernel.Models.FileReference` class, which contains `Url` and nullable `FileId`. Do not add a separate URL string and `FileId` pair or create a module-specific equivalent.
- Give each file role a clearly named property typed as `FileReference?` (for example, `Image` or `Logo`). If an entity uses multiple files, give each file its own `FileReference` property.
- Keep the API shape nested, for example `"image": { "url": "...", "fileId": 123 }`; use `null` for the whole property when removing the reference.
- Configure file references as owned properties in EF Core so their columns remain in the owning entity's table. Preserve existing column names and data when refactoring; do not create a separate file-reference table unless the feature explicitly requires it.
- When a module's file references need orphan cleanup, register its scanner with the existing `IFileReferenceScanner` infrastructure and verify that owned `FileReference` properties are included.

## EF Core migrations

- Register migrations with the module's write DbContext in that module's Persistence dependency-injection setup using `IModuleMigration` and `DbContextMigration<TWriteDbContext>`.
- Let the shared host migration runner apply registered module migrations; do not hard-code a module migration call in `Program.cs`.
- Create a migration only when the EF model differs from its latest snapshot. Never add an empty migration to silence a warning.
- Review generated migration operations before keeping them. Treat `DropColumn`, `DropTable`, and narrowing/required `AlterColumn` operations as potentially destructive; do not apply them without confirming the data and intended behavior.
- Do not suppress `PendingModelChangesWarning`. Generate the missing migration and verify that it represents the intended model change.

## Unit tests

After implementing a backend feature, add focused Unit Tests before considering the work complete.

- Keep tests in `tests/Ashop.UnitTest/` using xUnit facts.
- Use FluentAssertions for result and value assertions and Moq for application dependencies.
- Reference the affected Application project from `Ashop.UnitTest.csproj`; add module project references only when domain or contract types used by the tests are not already exposed through that project.
- Keep one feature or behavior under test per test class or file.
- Cover the handler's success path and meaningful failure branches, including missing resources, duplicate/existing data, invalid domain state, and repository non-execution paths.
- Test domain factories and validators when the feature introduces or changes business rules.
- Use `CancellationToken.None` for direct handler tests and verify repository calls with `It.IsAny<CancellationToken>()`.
- Assert `Ardalis.Result` status and value explicitly; do not turn business failures into success-shaped test expectations.
- If a test requires a new package, add its version to `Directory.Packages.props` and reference it through the test project using central package management.
- Do not replace existing tests merely to make a suite pass; remove or rewrite placeholder tests only when adding real coverage.

## k6 load tests

After implementing a backend feature with HTTP endpoints, add focused k6 tests before considering the work complete.

- Keep k6 scripts in `tests/k6/`; use one script per endpoint or feature scenario.
- Exercise the real HTTP route and use environment variables for the base URL and authentication data, for example `BASE_URL` and `ACCESS_TOKEN`.
- Keep smoke and load behavior in explicit scenarios; do not use only a hard-coded fixed VU count.
- Include thresholds for HTTP errors and response time, such as `http_req_failed: ['rate<0.01']` and `http_req_duration: ['p(95)<500']`.
- Use `check()` for required status codes and response fields, and group logically related requests with `group()`.
- Add setup data or request payloads as environment variables or from `setup()`; never commit real credentials or secrets.
- Clean up test-created resources when the endpoint behavior requires it.
- Start the Web application, then run the smallest relevant k6 script before completion:

  ```powershell
  k6 run tests/k6/<feature>.js
  ```

- Add scenarios for normal success, validation or authorization failures, missing resources, and duplicate or idempotent operations when supported by the endpoint.

## Verification

After implementation:

1. Build the smallest affected project; build the Web project when shared wiring or module registration changes.
2. Verify new endpoints, commands, handlers, and repository implementations are discovered and registered through the existing module scanning and DI patterns.
3. If a migration is created, inspect both `Up` and `Down` and verify the model snapshot was updated.
4. Run `dotnet test tests/Ashop.UnitTest/Ashop.UnitTest.csproj --nologo` and fix the implementation or tests until all Unit Tests pass.
