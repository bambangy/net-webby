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
| Switch or add a database provider | "Database providers" |
| Build/run/add a migration | "Build / run / migrate" |
| Know what's deliberately unfinished (so you don't "fix" it by accident) | "Current scope /
  explicitly not built yet" |

## Glossary

- **Module** — a self-contained feature (e.g. `Security`, `Cms`). Always exactly four projects:
  `.Domain` / `.Shared` / `.Infrastructure` / `.Web`. Never references another module.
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
   reflection or assembly scanning is used to discover modules.
4. **Every module is split into exactly four projects**: `Webby.Modules.{Name}.Domain`, `.Shared`,
   `.Infrastructure`, `.Web`. See "Adding a new module" below.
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
│   │                             # ISettingsAccessor, IThemeService. No implementation code lives here, ever.
│   ├── Webby.Core.Data/         # Provider-agnostic EF abstractions: WebbyDbContextBase,
│   │                             # ModelBuilderExtensions.ApplyModuleSchema, IRepository/EfRepository,
│   │                             # IUnitOfWork/EfUnitOfWork, DatabaseProvider enum + DatabaseProviderOptions
│   ├── Webby.Core.Adapter/      # THE ONLY project referencing Pomelo/Npgsql/SqlServer packages.
│   │                             # One extension method: DbContextOptionsBuilder.UseWebbyProvider(...)
│   ├── Webby.Core.Pipeline/     # Module bootstrap (AddModules/UseModules), ConfigurationSettingsAccessor
│   ├── Webby.Core.Theme/        # Theme switching: ThemeService, ThemeViewLocationExpander, AddCoreTheme()
│   └── Webby.Core.Web/          # Razor Class Library: SiteBrandingViewComponent, WebbyBaseController,
│                                 # AddWebbyWebModules/UseWebbyWebModules (wraps Core.Pipeline for web hosts),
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
│   ├── Cms/
│   │   └── Webby.Modules.Cms.Web/   # MVC Area "Cms": Controllers/Views at the project root (flattened) —
│   │                                 # HomeController.Index only — intentionally just the .Web project so
│   │                                 # far (no Domain/Shared/Infrastructure). CmsModule : IModule has an
│   │                                 # empty RegisterServices (nothing to register yet) and maps the
│   │                                 # "Cms/{controller}/{action}/{id?}" area route; registered in
│   │                                 # Program.cs's AddWebbyWebModules(...) alongside SecurityModule.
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

1. Create four projects under `src/Modules/{Name}/`: `Webby.Modules.{Name}.Domain`, `.Shared`,
   `.Infrastructure`, `.Web`, matching the Security module's reference pattern:
   - `Domain` → `Webby.Core.Shared` (+ the module's own `.Shared` if it needs a `SmartEnum` type
     from it)
   - `Shared` → `Webby.Core.Shared`
   - `Infrastructure` → `Domain`, `Shared`, `Webby.Core.Data`, `Webby.Core.Adapter`,
     `Webby.Core.Contract`, `Webby.Core.Shared`
   - `Web` → `Domain`, `Infrastructure`, `Shared`, `Webby.Core.Web`, `Webby.Core.Contract`
     (Razor Class Library, `Microsoft.NET.Sdk.Razor` with `AddRazorSupportForMvc=true` and
     `<FrameworkReference Include="Microsoft.AspNetCore.App" />`, MVC Area named after the module)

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
   from every other module's, so there's nothing to disambiguate.
4. Add `new {Name}Module()` to the hardcoded module list in `Webby.Presentation.Web/Program.cs`'s
   `AddWebbyWebModules(...)` call, and add a project reference from `Webby.Presentation.Web` to
   the new module's `.Web` project.
5. Add the module's `DbContext` to `Webby.Presentation.Migrator/Program.cs`'s module list, and a
   project reference from `Webby.Presentation.Migrator` to the module's `.Infrastructure` project.
6. Register the new projects in `src/Webby.slnx` under `/Modules/{Name}/`.
7. If the new module needs something another module owns, define a service interface in
   `Webby.Core.Contract` — never reference the other module directly.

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

`Webby.Presentation.Web/Program.cs` binds `DefaultRoute:{Area,Controller,Action}` to a
strongly-typed `DefaultRouteOptions` (in `Webby.Presentation.Web/Options/`) via the standard
`IOptions<T>` pattern, and builds the conventional `"default"` route from it instead of
hardcoding `Home`/`Index`:

```csharp
builder.Services.Configure<DefaultRouteOptions>(builder.Configuration.GetSection("DefaultRoute"));

var app = builder.Build();
var defaultRoute = app.Services.GetRequiredService<IOptions<DefaultRouteOptions>>().Value;

app.MapControllerRoute(
    name: "default",
    pattern: $"{{controller={defaultRoute.Controller}}}/{{action={defaultRoute.Action}}}/{{id?}}",
    defaults: string.IsNullOrWhiteSpace(defaultRoute.Area) ? null : new { area = defaultRoute.Area });
```

`DefaultRouteOptions` itself carries the `Controller`/`Action` defaults (`"Home"`/`"Index"`) as
property initializers, so missing config keys fall back sensibly rather than needing `??` at the
call site.

Currently set to `{ "Area": "Cms", "Controller": "Home", "Action": "Index" }` in
`appsettings.json`, so `/` resolves to the Cms module's Area-scoped `HomeController.Index()`.
To point the root at a different module later, change only that config section — no code change
needed, as long as the target module's `.Web` project is referenced by `Presentation.Web` (so its
`[Area]` controller is discoverable) and exposes a matching controller/action. Note: once
`DefaultRoute:Area` is set, Presentation.Web's own (non-Area) controllers can no longer be reached
through this route — a non-null `area` default only matches `[Area]`-attributed controllers.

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
attribute-routed (`[Route("error")]` + `[HttpGet("unhandled"|"403"|"404")]`), not conventional/area
routing, specifically so they stay reachable no matter which module's Area the default route
points at (an area-scoped controller would otherwise be unreachable unless the request's area
happens to match). All three share one view, `Views/Error/Error.cshtml`, via
`Webby.Core.Web.Models.ErrorViewModel` (`StatusCode`/`Title`/`Message`/`RequestId`).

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
response that reaches the end of the pipeline with an error status and no body yet — `/error/404`
and `/error/403` are wired; other status codes (e.g. 401) will themselves 404 against
`ErrorController` unless a matching route is added. Extend `ErrorController` the same way
(`[HttpGet("401")]` etc.) rather than adding a second error controller elsewhere.

## Current scope / explicitly not built yet

- The **Security** module is fully built out (fully custom auth — no
  `Microsoft.AspNetCore.Identity` — PBKDF2 password hashing via `Rfc2898DeriveBytes.Pbkdf2`,
  ASP.NET Core cookie authentication middleware for session).
- The **Cms** module exists only as `Webby.Modules.Cms.Web` (a bare Home/Index page to anchor the
  configurable default route) — no `Domain`/`Shared`/`Infrastructure`, no `IModule` yet, no posts/
  pages/categories/tags. When real Cms logic is built, follow "Adding a new module" above to fill
  in the other three projects.
- Membership is an empty placeholder solution folder.
- Security covers Login/Logout only — no registration flow, no password reset, no roles/
  authorization policies, no 2FA/lockout.
- No seeding mechanism (no default admin user). You must insert a `SecurityUser` row manually
  (with a hash/salt produced by `Pbkdf2PasswordHasher`) to test the login flow.
- LookUI is loaded from a pinned CDN URL (`unpkg.com/@lookui/core@<version>`) in
  `_CoreLayout.cshtml`, not vendored into the repo — there is no npm/build step for it yet. If this
  ever needs to work offline or be version-pinned via lockfile instead of a literal URL, that's the
  next step, not something already solved.
