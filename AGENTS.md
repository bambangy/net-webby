# AGENTS.md — Webby Agent Knowledge Base

This file follows the [agents.md](https://agents.md) open convention — the filename most AI
coding tools (Claude Code, Cursor, Aider, Copilot, Codex CLI, Jules, etc.) auto-discover without
being told where to look. It is the single, tool-agnostic source of truth for this repository —
there is deliberately no separate `CLAUDE.md`/tool-specific equivalent; keep this file current
instead of adding one. It documents the **current** modular-monolith architecture. If you are
looking for the older 3-layer design (`Webby.Core` / `Webby.Infrastructure` / `Webby.Web`), that
was replaced — its last state is recoverable at git commit `6f75da3` but should not be used as a
reference for new work.

## Quick start for an agent (read this first)

If you were just dropped into this repo to build something on top of it, you almost certainly
don't need to read this whole file end to end before your first edit. Jump to the section that
matches what you're doing:

| You need to... | Go to |
|---|---|
| Add a new feature module (the most common task when forking this as a starter) | "Adding a new module" |
| Understand why you can't just `ProjectReference` another module | "Non-negotiable architecture rules" #1–#3 |
| Add/change a database entity or column | "SmartEnum, ResultStatus, ErrorCode" + rule #5, #6, #7 |
| Style a view / add a page | "Webby's UI/JS layer is `@lookui/core`" below, then **check `lk-*` classes actually
  exist at https://bambangy.github.io/LookUI/docs/templates/ before inventing a class name** |
| Add a static asset (CSS/JS/image) | "Static assets and layout are centralized in Core.Web" |
| Change what `/` resolves to | "The default route is configurable" |
| Redirect on an exception, add MVC response helpers, or wire general/fallback routing | "Core.Web's MVC toolkit" |
| Detect/route by mobile, desktop, Android, iOS etc. | "Client platform detection" |
| Add business logic a controller calls (commands/queries/handlers) | "CQRS: commands, queries, handlers, dispatcher" |
| Add validation for a command/query | "CQRS" — a `FluentValidation` `AbstractValidator<T>` in `.Application`, nothing else to wire up |
| Notify another module without referencing it directly | "CQRS" — `IDomainEvent`/`IEventPublisher` |
| Rely on created/updated timestamps or soft-delete an entity | "Audit stamping, soft delete, and the clock abstraction" |
| Add a `/health` check for a module's dependency | "Health checks" |
| Switch or add a database provider | "Database providers" |
| Build/run/add a migration | "Build / run / migrate" |
| Know what's deliberately unfinished (so you don't "fix" it by accident) | "Current scope /
  explicitly not built yet" |

## Glossary

- **Module** — a self-contained feature (e.g. `Security`, `Cms`). Standard shape is five projects:
  `.Domain` / `.Shared` / `.Infrastructure` / `.Application` / `.Web`. Never references another module.
- **`.Application`** — a module's CQRS layer: command/query handlers (`ICommandHandler<>`,
  `IQueryHandler<,>` from `Webby.Core.Pipeline.Cqrs`) that orchestrate `.Infrastructure` and
  `Webby.Core.Contract` services. A module's `.Web` controller calls `IDispatcher.Send(...)`
  instead of taking a handler dependency directly. See "CQRS: commands, queries, handlers,
  dispatcher" below.
- **Core** (`Webby.Core.*`) — the reusable, packable framework layer. Modules and Presentation
  depend on Core; Core never depends on a module.
- **Presentation** (`Webby.Presentation.Web` / `.Migrator`) — the composition root. The only place
  that knows the full list of modules in use.
- **`IModule`** — the contract (`Webby.Core.Contract`) every module implements to register its
  services and routes with Presentation, without Presentation needing to know module internals.
- **LookUI** — the default UI/JS library (`@lookui/core`), loaded by CDN in `_CoreLayout.cshtml`.
  Not a Webby invention; see its own docs for real class names.
- **Schema/prefix isolation** — how modules share one database without colliding tables (schema on
  Postgres/SQL Server, table-name prefix on MySQL/MariaDB).

## What This Is

**Webby** is a .NET starter/scaffold for building **modern modular-monolith web apps** on
ASP.NET Core 10 — it is a *structural model*, not a product. "Modular monolith" means: one
deployable application, internally split into independent feature modules that cannot see each
other, composed together by a thin presentation layer. Webby's job is to make that structure
hard to violate by accident (enforced at the project-reference level, not by convention) and
cheap to extend (see "Adding a new module" below).

Webby is **not a CMS**. The `Cms` module that ships in this repo is one example module — proof
that the pattern works end-to-end — not the point of the project. The reusable part is the seven
`Webby.Core.*` projects; everything under `Modules/` and `Presentation/` is this solution's own
application built on top of that scaffold, and a fork is expected to delete `Cms`/`Membership` and
grow its own modules in their place.

Webby's UI/JS layer is **[`@lookui/core`](https://bambangy.github.io/LookUI/docs/)** — a
no-frills, zero-runtime-dependency JS + CSS component library — loaded by default in
`Webby.Core.Web`'s `_CoreLayout.cshtml`. Views style with LookUI's `lk-*` classes and `--lk-*`
design tokens (colors, spacing, radii), never hardcoded hex values or ad-hoc CSS frameworks, so
swapping LookUI's theme stylesheet re-skins the whole app.

### This repo is written to be AI-friendly

This file is designed so an AI coding agent can pick up this repo cold and extend it correctly on
the first try: every non-negotiable rule below exists because violating it breaks the module
isolation that is this project's entire reason to exist. Terms of work for an agent (human or AI)
making changes here:

- Read this file in full before adding a module, touching `Webby.Core.*`, or changing routing/DI
  wiring — don't infer the architecture from a single file in isolation.
- Follow the "Non-negotiable architecture rules" and "Adding a new module" recipe exactly; they
  are deliberately prescriptive so behavior is predictable across agents and humans alike.
- When a rule and a request conflict (e.g. "just reference the other module directly, it's
  faster"), the rule wins — flag the conflict instead of silently working around it.
- Keep this file current when you change the architecture it documents. A stale AGENTS.md is worse
  than none, because an agent will trust it.

## Non-negotiable architecture rules

1. **Modules never reference each other** — not via project reference, not transitively. The only
   allowed reference directions are `Core → Modules` and `Core → Presentation` and
   `Modules → Presentation`.
2. **Cross-module coordination happens only through shared contracts in `Webby.Core.Contract`.**
   The owning module implements an interface defined in Core.Contract and registers the
   implementation in DI inside its own `IModule.RegisterServices`. A consuming module (or
   Presentation.Web) only ever takes a constructor dependency on the Core.Contract interface type
   — never the concrete implementing type. DI resolves lazily at request time, so registration
   order between modules doesn't matter; the only real hazard is two modules defining
   mutually-dependent contracts, which must never happen.
3. **Module loading is compile-time and explicit.** `Webby.Presentation.Web`'s `Program.cs` holds
   a literal, hardcoded list of `IModule` instances (currently just `new SecurityModule()`). No
   reflection or assembly scanning is used to discover *modules*. (This is distinct from
   `AddWebbyCqrs` scanning one already-known module's own `.Application` assembly for its CQRS
   handlers — see below — which isn't module discovery and doesn't violate this rule.)
4. **Every module is split into exactly five projects**: `Webby.Modules.{Name}.Domain`, `.Shared`,
   `.Infrastructure`, `.Application`, `.Web`. See "Adding a new module" below. (`Security` and `Cms`
   predate the `.Application` layer and don't have one yet — see "Current scope" — add it to either
   only once it needs real command/query handler logic, not just to match the count.)
5. **Single shared database, not one database per module.** Every module's `DbContext` connects to
   the same connection string (`Database:ConnectionString` in config). Modules are isolated at the
   table level instead: on PostgreSQL/SQL Server each module's tables live under their own schema
   (`modelBuilder.HasDefaultSchema(...)`); on MySQL/MariaDB (which have no schema concept
   independent of the database) table names are prefixed instead (`security_users`). This is
   handled generically by `Webby.Core.Data.ModelBuilderExtensions.ApplyModuleSchema`, invoked from
   `WebbyDbContextBase.OnModelCreating` — a module only needs to override `ModuleSchemaName`.
6. **No hardcoded/compiled-in domain data.** The old project's `SeedData.cs` pattern (static C#
   lists feeding both EF `HasData()` migrations and in-memory repository fallbacks) is explicitly
   not used here. All real data lives in the database only. When seeding is eventually built, it
   must be a one-time database write (e.g. migration-time or startup check-then-insert), never a
   compiled-in list the app reads from instead of the database.
7. **State/option-valued entity columns are `SmartEnum<T>`, not a plain `enum` or free string.**
   See "SmartEnum, ResultStatus, ErrorCode" below.

## Solution structure

```
src/
├── Webby.slnx
├── Core/
│   ├── Webby.Core.Shared/       # Zero-dependency primitives: SmartEnum<T>, ErrorCode,
│   │                             # IErrorState/ErrorState, IResultStatus/ResultStatus, Guard, PagedResult<T>
│   ├── Webby.Core.Contract/     # Interfaces/DTOs only — IModule, ICurrentUserService, IAuthService,
│   │                             # ISettingsAccessor, IThemeService, IClientPlatformAccessor,
│   │                             # IDateTimeProvider, ICorrelationIdAccessor, IDomainEvent/
│   │                             # IDomainEventHandler/IEventPublisher. No implementation code lives here, ever.
│   ├── Webby.Core.Data/         # Provider-agnostic EF abstractions: WebbyDbContextBase (audit
│   │                             # stamping + soft-delete-on-delete + a global soft-delete query
│   │                             # filter — see "Audit stamping, soft delete, and the clock
│   │                             # abstraction"), ModelBuilderExtensions (ApplyModuleSchema,
│   │                             # ApplySoftDeleteQueryFilters), IRepository/EfRepository,
│   │                             # IUnitOfWork/EfUnitOfWork, DatabaseProvider enum +
│   │                             # DatabaseProviderOptions, Entities/ (IEntity/Entity, IdField +
│   │                             # Hashids codec, IAuditableEntity/AuditableEntity,
│   │                             # ISoftDeleteEntity), PagedRequest/PagedQueryableExtensions,
│   │                             # SystemDateTimeProvider + AddWebbyClock(),
│   │                             # HealthChecks/ (WebbyDbContextHealthCheck<T> + AddWebbyDbContextCheck<T>())
│   ├── Webby.Core.Adapter/      # THE ONLY project referencing Pomelo/Npgsql/SqlServer packages.
│   │                             # One extension method: DbContextOptionsBuilder.UseWebbyProvider(...)
│   ├── Webby.Core.Pipeline/     # Module bootstrap (AddModules/UseModules), ConfigurationSettingsAccessor,
│   │                             # Cqrs/ (ICommand/IQuery/ICommandHandler/IQueryHandler, Dispatcher —
│   │                             # now also runs FluentValidation IValidator<T> before a handler and
│   │                             # logs dispatch via ILogger<Dispatcher> — and AddWebbyCqrs, which also
│   │                             # scans for IDomainEventHandler<T> and IValidator<T>), Events/EventPublisher
│   ├── Webby.Core.Theme/        # Theme switching: ThemeService, ThemeViewLocationExpander, AddCoreTheme()
│   └── Webby.Core.Web/          # Razor Class Library: SiteBrandingViewComponent, WebbyBaseController,
│                                 # AddWebbyWebModules/UseWebbyWebModules (wraps Core.Pipeline for web hosts),
│                                 # Diagnostics/ (CorrelationIdMiddleware, HttpCorrelationIdAccessor,
│                                 # AddWebbyCorrelation/UseWebbyCorrelationId), Routing/MapWebbyHealthChecks,
│                                 # _CoreLayout.cshtml (loads LookUI by CDN), wwwroot/css/app.css (the only
│                                 # hand-written CSS — everything else comes from LookUI's own stylesheet)
├── Modules/
│   ├── Security/
│   │   ├── Webby.Modules.Security.Domain/          # SecurityUser entity, ISecurityUserRepository
│   │   ├── Webby.Modules.Security.Shared/           # SecurityConstants, PasswordPolicy, UserStatus (SmartEnum)
│   │   ├── Webby.Modules.Security.Infrastructure/   # SecurityDbContext, repositories, Pbkdf2PasswordHasher,
│   │   │                                            # CurrentUserService, AuthService
│   │   └── Webby.Modules.Security.Web/              # MVC Area "Security": Controllers/Views/Models at the
│   │   │                                            # project root (flattened, no Areas/Security/ nesting) —
│   │   │                                            # AccountController (Login/Logout), SecurityModule : IModule
│   │   │                                            # (predates `.Application` — see "Current scope")
│   ├── Cms/
│   │   ├── Webby.Modules.Cms.Domain/          # Category/Post/Page entities, I{Category,Post,Page}Repository
│   │   ├── Webby.Modules.Cms.Shared/          # CmsConstants
│   │   ├── Webby.Modules.Cms.Infrastructure/  # CmsDbContext, repositories
│   │   └── Webby.Modules.Cms.Web/   # MVC Area "Cms": Controllers/Views at the project root (flattened) —
│   │                                 # Home/Posts/Pages controllers. CmsModule : IModule registers the
│   │                                 # DbContext + repositories + a DB health check and maps the area
│   │                                 # routes; registered in Program.cs's AddWebbyWebModules(...)
│   │                                 # alongside SecurityModule. Still no `.Application` project (see
│   │                                 # "Current scope") — controllers call repositories directly, not
│   │                                 # through IDispatcher yet.
│   └── Membership/  # placeholder — no projects yet
├── Webby.Presentation.Web/        # Composition root: Program.cs wires modules/theme/settings together
└── Webby.Presentation.Migrator/   # Console app; centralized EF migration runner across all modules'
                                    # DbContexts, and the EF design-time startup project
```

## SmartEnum, ResultStatus, ErrorCode (Webby.Core.Shared)

These already exist and are the canonical primitives — do not invent competing types.

- `SmartEnum<T>` — reflection-based, string-valued smart enum base. Discovers public static
  fields/properties of type `T` on the concrete sealed class via `SmartEnumRegistry<T>`
  (`FromValue`, `TryParse`, `All`).
- `ErrorCode : SmartEnum<ErrorCode>` — **sealed**, lives entirely in Core.Shared. Because
  `IErrorState.Code` is typed concretely as `ErrorCode` (not a generic `SmartEnum<T>`), a module
  cannot define its own separate "FooErrorCode" type and have it type-check against
  `IErrorState`/`ResultStatus`. New error codes for module-specific failures are added as new
  `public static readonly ErrorCode X = new("...")` fields directly on this one class (see
  `InvalidCredentials`/`UserDisabled` added for the Security module). This is a real centralization
  point — if this becomes unwieldy as more modules are added, revisit the design (e.g. relax
  `IErrorState.Code` to `SmartEnum<ErrorCode>`-like genericity) rather than silently working around
  it.
- `IResultStatus` / `IResultStatus<T>`, `ResultStatus` / `ResultStatus<T>` — the project's
  operation-result wrapper (`IsSuccess`, `Message`, `Errors`, `Data`). Use this everywhere an
  operation can fail in an expected way (e.g. `IAuthService.SignInAsync` returns
  `Task<IResultStatus>`) instead of throwing or inventing a new result type.
- For any entity column representing a fixed set of value options (e.g. a `Status` column): type
  the domain property as a `SmartEnum<T>` subtype defined in the owning module's `*.Shared`
  project (e.g. `Webby.Modules.Security.Shared.UserStatus`), and convert it to/from a string column
  in the module's EF configuration via `.HasConversion(e => e.Value, v => T.FromValue(v))`. Never
  expose a raw string or a plain numeric `enum` for these columns.

## Adding a new module

1. Create five projects under `src/Modules/{Name}/`: `Webby.Modules.{Name}.Domain`, `.Shared`,
   `.Infrastructure`, `.Application`, `.Web`, matching the Security module's reference pattern
   (Security predates `.Application` — see "Current scope" — so use Cms's gap plus this section,
   not Security's current project list, as the template):
   - `Domain` → `Webby.Core.Shared` (+ the module's own `.Shared` if it needs a `SmartEnum` type
     from it)
   - `Shared` → `Webby.Core.Shared`
   - `Infrastructure` → `Domain`, `Shared`, `Webby.Core.Data`, `Webby.Core.Adapter`,
     `Webby.Core.Contract`, `Webby.Core.Shared`
   - `Application` → `Domain`, `Infrastructure`, `Shared`, `Webby.Core.Contract`,
     `Webby.Core.Shared`, `Webby.Core.Pipeline` (for `ICommandHandler<>`/`IQueryHandler<,>` —
     see "CQRS: commands, queries, handlers, dispatcher" below). Holds Commands/Queries and their
     handlers; a handler's constructor takes whatever `.Infrastructure` service or
     `Webby.Core.Contract` interface it needs (e.g. `ISecurityUserRepository`, `ICurrentUserService`)
     — it does not call another handler directly.
   - `Web` → `Domain`, `Infrastructure`, `Application`, `Shared`, `Webby.Core.Web`,
     `Webby.Core.Contract`, `Webby.Core.Pipeline` (for `IDispatcher`)
     (Razor Class Library, `Microsoft.NET.Sdk.Razor` with `AddRazorSupportForMvc=true` and
     `<FrameworkReference Include="Microsoft.AspNetCore.App" />`, MVC Area named after the module).
     A controller takes `IDispatcher` as a constructor dependency and calls
     `dispatcher.Send(new SomeCommand(...))` — it does not take a handler dependency directly.

   **Do not nest `Areas/{ModuleName}/` inside a module's `.Web` project.** Since the project
   already *is* exactly one area, that would just duplicate the module name in the path
   (`Webby.Modules.Cms.Web/Areas/Cms/Controllers/...`). Put `Controllers/`, `Views/`, `Models/`
   etc. directly at the project root instead — `[Area("{ModuleName}")]` on each controller is what
   actually assigns the area, not the folder. This only resolves correctly because
   `Webby.Core.Web`'s `AddWebbyWebModules` overrides `RazorViewEngineOptions.AreaViewLocationFormats`
   to search `/Views/{1}/{0}.cshtml` instead of the MVC default `/Areas/{2}/Views/{1}/{0}.cshtml`.
   **Caveat**: compiled views from every referenced module RCL are merged into one global view
   lookup by virtual path — two modules both shipping `Views/Account/Login.cshtml` will collide.
   Keep controller names reasonably distinct across modules. Do **not** add your own
   `Views/_ViewStart.cshtml` either — see "Static assets and layout are centralized in Core.Web"
   below for why there must be exactly one, living in `Webby.Core.Web`.
2. Give the module's `DbContext` (deriving from `WebbyDbContextBase`) a unique
   `ModuleSchemaName` — this is what isolates its tables in the single shared database.
3. Implement `IModule` in the module's `.Web` project (register services + DbContext via
   `UseWebbyProvider`, map the module's area route in `MapEndpoints`). **Use a literal
   area-prefixed route pattern, not `"{area:exists}/..."`** — e.g.
   `pattern: "Cms/{controller=Home}/{action=Index}/{id?}", defaults: new { area = "Cms" }`. Every
   module's `MapEndpoints` runs through the same `IEndpointRouteBuilder`, so two modules each
   registering a generic `"{area:exists}/{controller=X}/{action=Y}/{id?}"` route (differing only
   in their default controller/action) creates a genuine ambiguity for any URL that omits
   segments — e.g. a bare `/Cms` could resolve against *either* module's defaults depending on
   registration order. A literal area prefix makes each module's route pattern shape disjoint
   from every other module's, so there's nothing to disambiguate. In that same
   `RegisterServices`, also call `services.AddWebbyCqrs(typeof(SomeHandlerInApplication).Assembly)`
   to register the module's `.Application` handlers (see "CQRS" below) — any type works as the
   assembly marker, it's never actually constructed.
4. Add `new {Name}Module()` to the hardcoded module list in `Webby.Presentation.Web/Program.cs`'s
   `AddWebbyWebModules(...)` call, and add a project reference from `Webby.Presentation.Web` to
   the new module's `.Web` project.
5. Add the module's `DbContext` to `Webby.Presentation.Migrator/Program.cs`'s module list, and a
   project reference from `Webby.Presentation.Migrator` to the module's `.Infrastructure` project.
6. Register the new projects in `src/Webby.slnx` under `/Modules/{Name}/`.
7. If the new module needs something another module owns, define a service interface in
   `Webby.Core.Contract` — never reference the other module directly.

## CQRS: commands, queries, handlers, dispatcher (Core.Pipeline)

The standard shape for a module's business logic: a `.Web` controller never implements logic or
calls `.Infrastructure` directly — it builds a command/query object and hands it to
`IDispatcher`, which resolves and invokes the one handler registered for it in the module's own
`.Application` project. All of it lives in `Webby.Core.Pipeline.Cqrs`:

- `ICommand` / `ICommand<TResult>` / `IQuery<TResult>` — marker interfaces a module's `.Application`
  project defines concrete records/classes against, e.g.
  `public sealed record LoginCommand(string UserName, string Password) : ICommand<SecurityUser>;`
- `ICommandHandler<TCommand>` (→ `Task<IResultStatus>`), `ICommandHandler<TCommand, TResult>` and
  `IQueryHandler<TQuery, TResult>` (both → `Task<IResultStatus<TResult>>`) — one handler class per
  command/query, living in `.Application`, constructed from whatever `.Infrastructure` service or
  `Webby.Core.Contract` interface it needs. Reuses `Webby.Core.Shared`'s existing
  `IResultStatus`/`IResultStatus<T>` as the return type instead of inventing a separate CQRS result
  shape — a handler that fails sets `Errors` the same way any other `IResultStatus`-returning
  service already does in this codebase (or throws a `WebbyException` subtype — see "Core.Web's MVC
  toolkit" above — for the exception-filter path instead).
- `IDispatcher` (`Send(ICommand)`, `Send<TResult>(ICommand<TResult>)`, `Send<TResult>(IQuery<TResult>)`)
  — what a `.Web` controller actually takes a constructor dependency on. Implemented by
  `Dispatcher`, which resolves the matching `ICommandHandler`/`IQueryHandler` for the given
  command/query's runtime type off the **current request's** `IServiceProvider` and invokes it via
  `dynamic` (deliberately not hand-rolled reflection — dispatch isn't a hot path in a modular
  monolith; revisit with a compiled delegate cache if that changes).
- `AddWebbyCqrs(this IServiceCollection, params Assembly[] assemblies)` — called from a module's own
  `IModule.RegisterServices` (see "Adding a new module" step 3) with that module's `.Application`
  assembly. Scans it for concrete classes closing `ICommandHandler<>`/`ICommandHandler<,>`/
  `IQueryHandler<,>`/`IDomainEventHandler<>`/FluentValidation's `IValidator<>` and registers each as
  its closed interface, scoped — no per-handler `services.AddScoped<...>()` line needed — and also
  registers `IDispatcher` and `IEventPublisher`, both scoped (they capture the request-scoped
  `IServiceProvider`; registering either singleton would make it a captive dependency the first
  time it resolves a scoped handler). This scans one already-known module's own assembly for
  handlers, which is different from, and doesn't violate, rule #3's ban on reflection to *discover
  modules*.
- **Validation**: `Dispatcher` resolves `FluentValidation.IValidator<TRequest>` for the
  command/query's concrete runtime type (if a module registered one via `AddWebbyCqrs` scanning —
  a plain `public sealed class FooCommandValidator : AbstractValidator<FooCommand> { ... }` in
  `.Application` is enough, nothing else to wire up) and runs it **before** the handler. On failure
  it returns an `IResultStatus`/`IResultStatus<TResult>` whose `Errors` holds one
  `ErrorState.Make(ErrorCode.ValidationFailed, ...)` per FluentValidation failure — the handler
  never runs, and never has to re-check what the validator already covers.
- **Domain/integration events**: `Webby.Core.Contract.Events.IDomainEvent` is a marker a module's
  `.Application` (or `.Shared`, if another module needs the type to subscribe) defines records
  against, e.g. `public sealed record UserRegisteredEvent(Guid UserId) : IDomainEvent;`. A command
  handler that needs to notify another module without referencing it directly (rule #2) takes a
  constructor dependency on `IEventPublisher` and calls
  `await eventPublisher.PublishAsync(new UserRegisteredEvent(user.Id), ct);` after its own work is
  done. Any module's `IDomainEventHandler<UserRegisteredEvent>` registered via `AddWebbyCqrs`
  (even several, across different modules) gets invoked in turn by
  `Webby.Core.Pipeline.Events.EventPublisher`. This is for fire-and-forget side effects, not a
  request/response — an event handler returns `Task`, not `IResultStatus`.
- `Dispatcher` logs every dispatch (and a validation failure) via `ILogger<Dispatcher>` — combined
  with `Webby.Core.Web.Diagnostics.CorrelationIdMiddleware` (see "Structured logging and
  correlation" below), every log line for a request carries the same `CorrelationId` scope value.

Flow end to end: `Controller(IDispatcher dispatcher)` → `await dispatcher.Send(new
DoSomethingCommand(...))` → `Dispatcher` validates it (if a validator is registered), then resolves
`ICommandHandler<DoSomethingCommand>` from `.Application` → handler runs, built from
`.Infrastructure`/`Webby.Core.Contract` dependencies, optionally publishes a domain event, returns
`IResultStatus` → controller maps that to a response, typically via `WebbyBaseController`'s
`AddModelErrors`/`JsonSuccess`/`JsonFailure` (see "Core.Web's MVC toolkit" above).

## Audit stamping, soft delete, and the clock abstraction (Core.Data)

`WebbyDbContextBase` does this automatically for every entity implementing
`Webby.Core.Data.Entities.IAuditableEntity`/`ISoftDeleteEntity` (which `AuditableEntity`, the base
class every module entity so far derives from, implements both of) — a module never stamps these
columns or filters soft-deleted rows by hand:

- On `SaveChanges`/`SaveChangesAsync`, an **added** entity gets `CreatedTime`/`CreatedBy` set; a
  **modified** entity gets `LastUpdateTime`/`LastUpdatedBy` set (`LastUpdateTime` is also mapped as
  an EF concurrency token — see `AuditableEntityConfigurationExtensions` — so a stale update throws
  `DbUpdateConcurrencyException` instead of silently clobbering a newer write).
- A **deleted** `ISoftDeleteEntity` is turned into an **update** instead: `DeletedTime`/`DeletedBy`
  are set and the row is kept, never actually removed by `SaveChanges`.
- `ModelBuilderExtensions.ApplySoftDeleteQueryFilters` (called from `OnModelCreating`) adds a global
  EF query filter excluding `DeletedTime != null` rows for every `ISoftDeleteEntity`, so a module's
  normal queries never see a soft-deleted row without asking — use `IgnoreQueryFilters()` on the
  rare query that needs to see them too (e.g. an admin "restore" screen).
- The "who" comes from `Webby.Core.Contract.Security.ICurrentUserService` (falls back to `"System"`
  for `CreatedBy` — required/non-null — or `null` for `LastUpdatedBy`/`DeletedBy` when there's no
  authenticated user, e.g. a background job); the "when" comes from
  `Webby.Core.Contract.IDateTimeProvider` (default implementation `Webby.Core.Data.SystemDateTimeProvider`,
  registered via `services.AddWebbyClock()` — call it once from the composition root, alongside
  `AddCoreSettings`/`AddCoreTheme`). Neither is required: `WebbyDbContextBase`'s single-argument
  constructor (used by the Migrator, which constructs module `DbContext`s directly, outside DI)
  falls back to no current user and a fresh `SystemDateTimeProvider`.
- **A module's own `DbContext` must expose a second constructor** taking
  `(DbContextOptions<TContext> options, ICurrentUserService currentUserService, IDateTimeProvider dateTimeProvider)`
  alongside the plain `DbContextOptions<TContext>`-only one, both delegating to the matching
  `WebbyDbContextBase` constructor — see `SecurityDbContext`/`CmsDbContext` for the pattern.
  `AddDbContext<TContext>` picks the richer constructor automatically via `ActivatorUtilities` when
  running under DI (Presentation.Web); the Migrator's direct `new TContext(options)` still uses the
  simple one. Skipping the second constructor silently disables audit stamping for that module —
  it isn't a compile error.
- Need "now" somewhere that isn't a `DbContext` (an expiry check, a scheduled-task window, ...)?
  Take a constructor dependency on `Webby.Core.Contract.IDateTimeProvider` instead of calling
  `DateTime.UtcNow` directly, for the same testability reason `WebbyDbContextBase` does.

## Structured logging and correlation (Core.Web)

`Webby.Core.Web.Diagnostics.CorrelationIdMiddleware` reads `X-Correlation-Id` off the request (or
generates one), stores it on `HttpContext.Items`, echoes it back on the response, and wraps the
rest of the pipeline in an `ILogger` scope (`{ CorrelationId }`) so every log line written while
handling that request — including `Dispatcher`'s own dispatch/validation-failure logs — carries it.
Registered by `AddWebbyWebModules` (`AddWebbyCorrelation`, scoped `ICorrelationIdAccessor` —
`Webby.Core.Contract.Diagnostics.ICorrelationIdAccessor`, same shape as `ICurrentUserService`/
`IClientPlatformAccessor` — for a module/controller that wants the current id directly); wired into
the pipeline via `app.UseWebbyCorrelationId()` in `Program.cs`, placed early (before `UseRouting()`)
so even a request that never reaches a controller is still correlated. This is log correlation
only — no Serilog/OpenTelemetry/distributed-tracing exporter is wired up yet.

## Health checks (Core.Data + Core.Web)

A module adds a DB connectivity check for its own `DbContext` from `IModule.RegisterServices`:
`services.AddHealthChecks().AddWebbyDbContextCheck<SecurityDbContext>("security-db");` (see
`SecurityModule`/`CmsModule`). `Webby.Core.Data.HealthChecks.WebbyDbContextHealthCheck<TContext>`
just calls `Database.CanConnectAsync()` — provider-agnostic, like the rest of Core.Data. Every
module's checks are aggregated at one endpoint, mapped by `Webby.Core.Web.Routing`'s
`MapWebbyHealthChecks()` (`app.MapWebbyHealthChecks();` in `Program.cs`, default pattern `/health`).
Add a module-specific check (e.g. an external API dependency) the same way: resolve
`IHealthChecksBuilder` via `services.AddHealthChecks()` (safe to call more than once — checks
accumulate) and call `.AddCheck<T>(...)` on it.

## Static assets and layout are centralized in Core.Web

`Webby.Core.Web/wwwroot/` (served at `/_content/Webby.Core.Web/...`) is the **only** place static
assets (CSS/JS/the LookUI library/favicon) live — `Webby.Presentation.Web` and the module `.Web`
projects have no `wwwroot` of their own. The old `dotnet new mvc` scaffold's Bootstrap/jQuery
`wwwroot` and `_Layout.cshtml` were removed from `Webby.Presentation.Web` for exactly this reason.
If a specific project ever needs to override one asset, ASP.NET Core's static web assets already
support that for free: a file at the same relative path in the *consuming* app's own `wwwroot`
wins over a referenced RCL's copy — add the override file there rather than forking the whole
asset.

Likewise there is exactly **one** `_ViewStart.cshtml` in the whole solution, in
`Webby.Core.Web/Views/_ViewStart.cshtml`, setting `Layout = "/Views/Shared/_CoreLayout.cshtml"`.
**Do not add a `_ViewStart.cshtml` to a module's `.Web` project or to Presentation.Web.** This
was a real bug found and fixed while centralizing the static assets: `_ViewStart.cshtml`
discovery is a *runtime* path walk across the merged compiled-view set of every referenced
assembly (unlike `_ViewImports.cshtml`, which is purely compile-time and per-project — safe to
duplicate). Since the flattened module folders (see above) all put `_ViewStart.cshtml` at the
same virtual path `/Views/_ViewStart.cshtml`, having more than one is a path collision — only one
wins, and it's not guaranteed to be the one you meant. Keeping a single copy in Core.Web avoids
the collision entirely instead of relying on every module's copy staying byte-for-byte identical.

## The default route ("/") is configurable

`Webby.Presentation.Web/Program.cs` binds `DefaultRoute:{Area,Controller,Action}` to
`Webby.Core.Web.Routing.DefaultRouteOptions` via the standard `IOptions<T>` pattern, and maps the
conventional `"default"` route from it via `Webby.Core.Web.Routing.WebbyRoutingExtensions`'
`MapWebbyDefaultRoute` instead of hardcoding `Home`/`Index` inline in Program.cs:

```csharp
builder.Services.Configure<DefaultRouteOptions>(builder.Configuration.GetSection("DefaultRoute"));

var app = builder.Build();
var defaultRoute = app.Services.GetRequiredService<IOptions<DefaultRouteOptions>>().Value;

app.UseWebbyWebModules();                               // maps each module's area routes first
app.MapWebbyDefaultRoute(defaultRoute).WithStaticAssets(); // the one conventional "default" route
app.MapWebbyFallback();                                  // catch-all for anything neither matched
```

`DefaultRouteOptions` itself carries the `Controller`/`Action` defaults (`"Home"`/`"Index"`) as
property initializers, so missing config keys fall back sensibly rather than needing `??` at the
call site. It lives in Core.Web (not Presentation.Web) specifically so another composition root
built on the framework packages gets the same configurable-default-route behavior for free.

Currently set to `{ "Area": "Cms", "Controller": "Home", "Action": "Index" }` in
`appsettings.json`, so `/` resolves to the Cms module's Area-scoped `HomeController.Index()`.
To point the root at a different module later, change only that config section — no code change
needed, as long as the target module's `.Web` project is referenced by `Presentation.Web` (so its
`[Area]` controller is discoverable) and exposes a matching controller/action. Note: once
`DefaultRoute:Area` is set, Presentation.Web's own (non-Area) controllers can no longer be reached
through this route — a non-null `area` default only matches `[Area]`-attributed controllers.

`MapWebbyFallback` (default redirect target `/error/404`) is a belt-and-braces catch-all for a
request neither a module's area route nor the default route matched; it's a complement to
`UseStatusCodePagesWithReExecute("/error/{0}")` below, not a replacement for it.

## Database providers

Supported: MySQL, MariaDB, PostgreSQL, SQL Server — selected via `Database:Provider` in
config (`MySql` | `MariaDb` | `PostgreSql` | `SqlServer`) and routed through
`Webby.Core.Adapter.DbContextOptionsBuilderExtensions.UseWebbyProvider`. MySQL and MariaDB both go
through Pomelo (no separate MariaDB package exists).

**EF Core is pinned to the 9.0.x line solution-wide** (currently 9.0.23 for
Microsoft.EntityFrameworkCore/.SqlServer/.Design/.Relational, 9.0.4 for Npgsql, 9.0.0 for Pomelo).
This is deliberate, not an oversight: `Pomelo.EntityFrameworkCore.MySql` has not released a version
compatible with EF Core 10/11 yet (those are already out, at 11.0.0, for the Microsoft/Npgsql
packages). Do not bump EF Core past 9.0.x in any project until Pomelo catches up, or you will
break MySQL/MariaDB support via NuGet version unification. Re-check Pomelo's latest release
periodically.

**Known NuGet advisory**: Pomelo 9.0.0 pulls in `MySqlConnector` 2.4.0, which has a known moderate
severity vulnerability (NU1902 build warning, GHSA-473q-m89c-ghf8). No newer Pomelo release exists
to fix this yet — tracked as a pass-through risk, not something to silently suppress.

No SQLite/zero-config dev fallback exists — all four supported providers need a running server.
Set `Database:ConnectionString` (and `Provider`) in `appsettings.Development.json` or user secrets
before running.

## Two outputs from one solution

This repo produces two distinct things, and they're kept deliberately separate via
`src/Directory.Build.props` (`IsPackable=false` by default) plus an explicit opt-in on each
`Webby.Core.*` project:

1. **Runnable apps** — `Webby.Presentation.Web` and `Webby.Presentation.Migrator`. Run these
   directly via their `.csproj`/the `.slnx` (`dotnet run --project ...`). Not packable.
2. **A reusable framework** — the seven `Webby.Core.*` projects (`Shared`, `Contract`, `Data`,
   `Adapter`, `Pipeline`, `Theme`, `Web`), packable as NuGet packages (`dotnet pack`), so the same
   modular-monolith SaaS-MVC framework can be depended on from other solutions without copying
   source. Module projects (`Webby.Modules.*`) and Presentation projects are intentionally
   **not** packable — they're this solution's own application code/example module, not the
   reusable part.

```bash
# Produce the 7 Webby.Core.* nupkgs (nothing else) into artifacts/packages/
dotnet pack src/Webby.slnx -c Release -o artifacts/packages
```

Package dependencies between Core projects are plain `ProjectReference`s in source — `dotnet pack`
automatically turns those into `PackageReference`-style NuGet dependencies in the generated
`.nuspec` (verified: e.g. `Webby.Core.Web`'s package depends on `Webby.Core.Contract`,
`Webby.Core.Pipeline`, `Webby.Core.Shared` at the same version, plus a `FrameworkReference` to
`Microsoft.AspNetCore.App`). All seven packages currently version together at `0.1.0` via the
shared `<Version>` in `Directory.Build.props` — bump it there, not per-project, unless the
packages are deliberately being split to version independently later.

`dotnet pack` warns that each package is "missing a readme" (NuGet best-practice nag, not an
error) — add a `PackageReadmeFile` per project if/when these are published somewhere real.

## Build / run / migrate

```bash
# Build everything
dotnet build src/Webby.slnx

# Run the web app
dotnet run --project src/Webby.Presentation.Web

# Add a migration for a module (run from src/Webby.Presentation.Migrator)
dotnet ef migrations add <Name> --project ../Modules/Security/Webby.Modules.Security.Infrastructure --startup-project .

# Apply all modules' pending migrations to the configured database
dotnet run --project src/Webby.Presentation.Migrator
# or target one module only:
dotnet run --project src/Webby.Presentation.Migrator -- Security
```

## Generic error handling (Core.Web)

`Webby.Core.Web/Controllers/ErrorController.cs` provides module-independent error pages —
attribute-routed (`[Route("error")]` + `[HttpGet("unhandled"|"400"|"401"|"403"|"404"|"500")]`), not
conventional/area routing, specifically so they stay reachable no matter which module's Area the
default route points at (an area-scoped controller would otherwise be unreachable unless the
request's area happens to match). All actions share one view, `Views/Error/Error.cshtml`, via
`Webby.Core.Web.Models.ErrorViewModel` (`StatusCode`/`Title`/`Message`/`RequestId`), and each one
explicitly sets `Response.StatusCode` itself (so a direct hit on e.g. `/error/404` actually returns
404, not 200 — re-execute below already preserves the original status, but a direct request
wouldn't otherwise get one). `Unhandled()` answers both `/error/unhandled` (the
`UseExceptionHandler` target, below) and `/error/500` (a plain re-executed 500).

Wired up in `Webby.Presentation.Web/Program.cs`:

```csharp
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error/unhandled");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/error/{0}");
```

`UseStatusCodePagesWithReExecute` re-executes the pipeline at `/error/{statusCode}` for any
response that reaches the end of the pipeline with an error status and no body yet — `400`/`401`/
`403`/`404`/`500` are wired; any other status code will itself 404 against `ErrorController` unless
a matching route is added. Extend `ErrorController` the same way (`[HttpGet("409")]` etc.) rather
than adding a second error controller elsewhere, and add the matching entry to
`WebbyExceptionFilterOptions` below if an exception should map to it.

That middleware-level pair only catches what reaches the end of the pipeline with no body yet —
an exception thrown and left unhandled *inside* a controller action needs its own handling, which
is what the rest of this section covers.

## Core.Web's MVC toolkit: exception filter, base controller, routing extensions

These three pieces exist so a module's controllers get the same cross-cutting MVC behavior
without each module writing its own try/catch, JSON envelope shape, or route-mapping boilerplate.
None of it is required — a module's controllers don't have to derive from
`WebbyBaseController` or throw `WebbyException` — but it's there so they don't have to reinvent it.

**`Webby.Core.Shared.Exceptions.WebbyException`** (and `BadRequestException` / `UnauthorizedException`
/ `ForbiddenException` / `NotFoundException` / `InternalServerException` / `ValidationException`) —
a small exception hierarchy carrying an `ErrorCode` and an optional `FriendlyMessage`, so a module
can `throw new NotFoundException()` or `throw new NotFoundException("User 42 not found.")` from a
service/controller instead of inventing its own exception type and status-mapping logic. Every
subclass's constructor takes an optional `message` (falls back to a sensible default string) and an
optional `friendlyMessage` — "thrown with a message or without one" both work. Lives in Core.Shared
(not Core.Web) because it's a value-ish primitive, same as `ErrorCode`/`IErrorState`, not something
that depends on ASP.NET Core. A module can also throw the base `WebbyException` directly with its
own `ErrorCode` for a case that doesn't fit one of these five, or derive its own subclass.

**`Webby.Core.Web.Filters.WebbyExceptionFilter`** — an `IExceptionFilter` registered globally on
`MvcOptions.Filters` by `AddWebbyWebModules`, so every controller action across every module gets
it automatically; nothing to opt into per-controller. On an unhandled exception it:
- Does nothing (lets the framework's developer exception page show) when
  `WebbyExceptionFilterOptions.SuppressInDevelopment` (default `true`) and the host is in
  Development — don't flip this off globally just to see a stack trace locally; that's what it's for.
- Otherwise resolves an HTTP status code by walking the exception's type hierarchy against
  `WebbyExceptionFilterOptions.StatusCodesByExceptionType` (seeded `BadRequestException`→400,
  `UnauthorizedException`→401, `ForbiddenException`→403, `NotFoundException`→404,
  `InternalServerException`→500, falling back to `UnhandledStatusCode` = 500 for anything else —
  including a plain, non-`WebbyException` exception). For a normal page request it sets
  `context.Result = new StatusCodeResult(statusCode)` — a body-less result, so
  `app.UseStatusCodePagesWithReExecute("/error/{0}")` (already wired in Program.cs) re-executes the
  pipeline at `/error/{statusCode}` against `ErrorController`, and the *original* request ends up
  with that exact status code (400/401/403/404/500/...), not a 302 that would mask it as 200. For a
  request `Webby.Core.Web.Http.RequestExtensions.IsAjaxOrJsonRequest()` flags as AJAX/JSON, it
  instead returns a JSON `{ success: false, code, message }` envelope directly, with that same
  status code set on the response.
- A module adds its own exception-type mappings via the `IEnumerable<IModule>` overload of
  `AddWebbyWebModules`: `services.AddWebbyWebModules(config, modules, o =>
  o.MapStatusCode<MyModuleException>(409))` — and must also add a matching
  `[HttpGet("409")]` action to `ErrorController` (see "Generic error handling" above), or the
  re-execute itself 404s. This is the layer to extend, not a second `IExceptionFilter` registered
  elsewhere — the dictionary lookup already handles "multiple exception types, multiple status
  codes" without needing a chain of filters.
- This is a complement to, not a replacement for, `app.UseExceptionHandler("/error/unhandled")` in
  Program.cs: the filter only sees exceptions raised during MVC action execution; anything outside
  that (middleware, routing) still falls through to the pipeline-level handler.

**`Webby.Core.Web.Controllers.WebbyBaseController`** — still an *optional* convenience base (a
module's controller does not have to derive from it), now with wrapper methods for the response
shapes that come up repeatedly in an MVC action: `RedirectToError(statusCode)`,
`AddModelErrors(IResultStatus)` (copies `IResultStatus.Errors` into `ModelState`, keyed by each
error's `ErrorCode.Value`), `JsonSuccess(data, message)` / `JsonFailure(IResultStatus)` (uniform
JSON envelopes for AJAX-style actions), `FlashSuccess(message)` / `FlashError(message)` (TempData
under fixed keys `Webby.Flash.Success` / `Webby.Flash.Error`, for a Post-Redirect-Get flash
message), `CurrentUserId` (shorthand for `CurrentUser.UserId`), and `ClientPlatform` (shorthand for
`IClientPlatformAccessor.Current` — see "Client platform detection" below). Keep new wrappers here
generic across modules — anything module-specific belongs in that module's own controller base,
not here.

**`Webby.Core.Web.Routing.WebbyRoutingExtensions`** — `MapWebbyDefaultRoute` and `MapWebbyFallback`
(see "The default route is configurable" above), plus `WebModuleExtensions.UseWebbyWebModules` for
module-area routing. Together these are "general routing" in the sense of: module routes first
(`UseWebbyWebModules`), then the single conventional default route
(`MapWebbyDefaultRoute`), then a catch-all fallback (`MapWebbyFallback`) — call them in that order
in a composition root's `Program.cs` so later, lower-priority routes don't shadow a module's own.

## Client platform detection (mobile / desktop / Android / iOS)

Coarse, User-Agent-based client classification — not a full device-detection service, good enough
to drive routing/UI decisions without an external dependency:

- `Webby.Core.Shared.Enums.DeviceType` (`Desktop`/`Mobile`/`Tablet`/`Unknown`) and
  `Webby.Core.Shared.Enums.ClientOperatingSystem` (`Windows`/`MacOs`/`Linux`/`Android`/`Ios`/`Unknown`)
  — plain enums, not `SmartEnum<T>`: rule #7 is about entity *columns*, and this value is never
  persisted, so it doesn't apply here.
- `Webby.Core.Shared.ClientPlatformInfo` — the DTO (`DeviceType`, `OperatingSystem`, `UserAgent`,
  plus `IsMobile`/`IsTablet`/`IsDesktop`/`IsAndroid`/`IsIos`/etc. convenience booleans) and
  `Webby.Core.Shared.ClientPlatformParser.Parse(string? userAgent)` — pure string-matching, kept in
  Core.Shared (zero ASP.NET Core dependency) so the heuristics are unit-testable on their own and
  reusable anywhere a raw User-Agent shows up, not just the live request.
- `Webby.Core.Contract.Platform.IClientPlatformAccessor` (`Current` property) — the contract a
  module's controller/service takes a dependency on, same shape as `ICurrentUserService`.
  Implemented by `Webby.Core.Web.Platform.HttpClientPlatformAccessor`, which reads
  `IHttpContextAccessor`'s current request and feeds its User-Agent header to
  `ClientPlatformParser`. Registered scoped, automatically, by `AddWebbyWebModules` (via
  `WebbyPlatformExtensions.AddWebbyClientPlatform`) — no per-module wiring needed, unlike
  `ICurrentUserService` (which the Security module registers itself because it needs claims data).
- `Webby.Core.Web.Platform.WebbyPlatformRoutingOptions` / `WebbyClientPlatformRoutingMiddleware` —
  the "navigate route based on platform" half: a rule list (`o.When(p => p.IsMobile, "/mobile")`,
  evaluated in order, first match wins) that the middleware uses to 302-redirect a request to a
  different path prefix before routing even runs (an MVC filter can't do this — the target may be
  a whole separate route tree). Empty by default, so it's a no-op until a rule is added; add rules
  via `AddWebbyWebModules`'s `configurePlatformRouting` callback, then wire the middleware itself
  into the pipeline with `app.UseWebbyClientPlatformRouting()` **before** `app.UseRouting()` (see
  Program.cs) — registering the option alone does nothing without that middleware call. The
  middleware skips any request whose last path segment contains a `.` (treated as a static asset),
  so a platform rule doesn't also rewrite `/css/app.css` requests.

## Current scope / explicitly not built yet

- The **Security** module is fully built out (fully custom auth — no
  `Microsoft.AspNetCore.Identity` — PBKDF2 password hashing via `Rfc2898DeriveBytes.Pbkdf2`,
  ASP.NET Core cookie authentication middleware for session) but predates the `.Application`/CQRS
  layer — `AccountController` still calls `IAuthService` directly. Not yet retrofitted to
  `ICommandHandler`/`IDispatcher`; do that only if/when asked, not as a drive-by cleanup.
- The **Cms** module has `Domain`/`Shared`/`Infrastructure`/`Web` (entities, repositories, DbContext,
  Home/Posts/Pages controllers, `CmsModule : IModule`) but still no `.Application` project —
  `Webby.Modules.Cms.Web`'s controllers call its repositories directly, not through
  `IDispatcher`/`ICommandHandler`. When real Cms business logic (not just CRUD-through-repository)
  is needed, follow "Adding a new module" to fill in that one remaining project.
- Membership is an empty placeholder solution folder.
- Security covers Login/Logout only — no registration flow, no password reset, no roles/
  authorization policies, no 2FA/lockout.
- No seeding mechanism (no default admin user). You must insert a `SecurityUser` row manually
  (with a hash/salt produced by `Pbkdf2PasswordHasher`) to test the login flow.
- No test project exists anywhere in the solution yet (`Webby.Core.*` or any module) — `SmartEnum`,
  `ClientPlatformParser`, `Dispatcher`'s validation/dispatch, `ApplyModuleSchema`/
  `ApplySoftDeleteQueryFilters` etc. are all exercised only by running the app, not by CI.
- LookUI is loaded from a pinned CDN URL (`unpkg.com/@lookui/core@<version>`) in
  `_CoreLayout.cshtml`, not vendored into the repo — there is no npm/build step for it yet. If this
  ever needs to work offline or be version-pinned via lockfile instead of a literal URL, that's the
  next step, not something already solved.
