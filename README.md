<div align="center">

# 🌐 Webby

**A .NET starter kit for modern modular-monolith apps — one deployable app, independent feature
modules, UI powered by [LookUI](https://bambangy.github.io/LookUI/docs/).**

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![EF Core](https://img.shields.io/badge/EF%20Core-9.0-512BD4?logo=dotnet)](https://learn.microsoft.com/ef/core/)
[![Databases](https://img.shields.io/badge/DB-MySQL%20%7C%20MariaDB%20%7C%20PostgreSQL%20%7C%20SQL%20Server-4479A1)](#-database-support)
[![Architecture](https://img.shields.io/badge/architecture-modular%20monolith-success)](#-architecture)
[![UI](https://img.shields.io/badge/UI-%40lookui%2Fcore-1a1a2e)](https://bambangy.github.io/LookUI/docs/)

</div>

---

Webby is a **structural model for modern .NET apps**, not a product in itself: it's the skeleton
you fork to build a modular-monolith MVC app the way a modern monolith should be — **modular by
construction, not by convention**. Features live in self-contained modules that physically cannot
reach into each other — the compiler enforces it, not a style guide. Add a feature by dropping in
a new module; never by threading a reference through the whole codebase.

Webby is **not a CMS framework** — the `Cms` module in this repo is one example module, included
to prove the pattern end-to-end, not the point of the project. Fork it to build a SaaS app, an
admin console, a CMS, a marketplace — anything that benefits from independently-built,
independently-owned feature modules sharing one deployable app and one database.

## ✨ Why Webby

- 🧩 **True module isolation** — every feature module is split into `Domain` / `Shared` /
  `Infrastructure` / `Web` projects that can never reference a sibling module, enforced at the
  project-reference level. Cross-module needs go through shared contracts, not shortcuts.
- 🗄️ **One database, cleanly partitioned** — every module shares a single connection, isolated by
  schema on PostgreSQL/SQL Server and by table prefix on MySQL/MariaDB. No per-module database
  sprawl to operate.
- 🔌 **Four database providers, one codebase** — MySQL, MariaDB, PostgreSQL, and SQL Server are all
  first-class, switchable with a single config value.
- 🔐 **Auth without the black box** — the Security module hand-rolls session auth on top of
  ASP.NET Core's own cookie middleware and PBKDF2 password hashing, so there's no framework magic
  to reverse-engineer when something goes wrong.
- 🎨 **[LookUI](https://bambangy.github.io/LookUI/docs/) as the default design system** — a
  no-frills, zero-runtime-dependency JS + CSS library, loaded by default in every page. Views use
  LookUI's `lk-*` classes and `--lk-*` design tokens instead of hardcoded styling, so swapping its
  theme stylesheet re-skins the whole app with no Razor changes.
- 🧱 **Compile-time composition** — the app's module list is a literal line of code in
  `Program.cs`. What's running is always exactly what you can see in source control.
- 🤖 **Built to be AI-friendly** — [`AGENTS.md`](./AGENTS.md) is a single, tool-agnostic rulebook
  (works with Claude, Cursor, Aider, Copilot, etc.) documenting the non-negotiable architecture
  rules and the exact recipe for adding a module, so an AI agent can extend this repo correctly on
  the first try instead of guessing at conventions from scattered examples.

## 🏗️ Architecture

```
                         ┌─────────────────────────┐
                         │   Webby.Presentation.Web  │   ← composition root
                         │   (Program.cs wires it    │
                         │    all together)          │
                         └────────────┬─────────────┘
                                      │ references
                 ┌────────────────────┼────────────────────┐
                 ▼                    ▼                    ▼
        ┌────────────────┐   ┌────────────────┐   ┌─────────────────┐
        │ Webby.Core.*    │   │ Modules.Security.Web │  (future: Cms, Membership)
        │ (shared         │◄──┤ (MVC Area, IModule)  │
        │  framework)     │   └──────────┬──────────┘
        └────────────────┘              │
                                          ▼
                              Domain / Shared / Infrastructure
                              (never references another module)
```

Modules talk to each other **only** through interfaces defined in `Webby.Core.Contract` — the
owning module implements and registers one, the consumer injects it. There is no event bus, no
reflection-based discovery: the whole system is explicit, typed, and traceable.

See **[AGENTS.md](./AGENTS.md)** for the full architectural rulebook, module layout, and
conventions — written for both humans and AI coding agents working in this repo.

## 📦 Solution layout

| Project | Responsibility |
|---|---|
| `Webby.Core.Shared` | Zero-dependency primitives: `SmartEnum<T>`, `ErrorCode`, `IResultStatus`/`ResultStatus`, `Guard`, `PagedResult<T>` |
| `Webby.Core.Contract` | Interfaces only — `IModule`, `ICurrentUserService`, `IAuthService`, `ISettingsAccessor`, `IThemeService` |
| `Webby.Core.Data` | Provider-agnostic EF base (`WebbyDbContextBase`), generic repository/UoW, schema-vs-prefix table isolation |
| `Webby.Core.Adapter` | The only project that touches a concrete EF provider package (Pomelo / Npgsql / SQL Server) |
| `Webby.Core.Pipeline` | Module bootstrap (`AddModules`/`UseModules`), config-backed settings accessor |
| `Webby.Core.Theme` | Folder-based theme switching and view-location override |
| `Webby.Core.Web` | Shared MVC/static-asset Razor Class Library — module registration helpers, site branding, your design-system assets |
| `Webby.Modules.Security.*` | Fully custom authentication module — PBKDF2 hashing, cookie sessions, Login/Logout area |
| `Webby.Presentation.Web` | The actual running application — composes modules, nothing module-specific lives here |
| `Webby.Presentation.Migrator` | Centralized EF migration runner across every module's `DbContext` |

## 📤 Two outputs, one solution

- **Run the app**: `dotnet run --project src/Webby.Presentation.Web` — the actual running
  application, composing whichever modules are wired into `Program.cs`.
- **Reuse the framework**: `dotnet pack src/Webby.slnx -c Release -o artifacts/packages` builds
  the seven `Webby.Core.*` projects as standalone NuGet packages — drop them into any other
  solution to build a new modular-monolith SaaS MVC app on the same foundation, without copying
  source. Modules and the Presentation layer are intentionally not packaged; they're this
  solution's own application, not the reusable part.

## 🚀 Getting started

**Prerequisites:** [.NET 10 SDK](https://dotnet.microsoft.com/download), and a running MySQL,
MariaDB, PostgreSQL, or SQL Server instance (there's no zero-config/SQLite dev mode — all four
supported providers need a real server).

```bash
# 1. Clone and restore
git clone <this-repo>
cd net-webby

# 2. Point at your database (appsettings.Development.json or user-secrets)
#    { "Database": { "Provider": "PostgreSql", "ConnectionString": "..." } }

# 3. Apply migrations for every module
dotnet run --project src/Webby.Presentation.Migrator

# 4. Run the app
dotnet run --project src/Webby.Presentation.Web
```

## 🗺️ Roadmap

- [x] Core framework layer (`Webby.Core.*`)
- [x] Security module — custom auth (login/logout)
- [x] Configurable default route (`DefaultRoute` in config, currently pointed at Cms)
- [x] LookUI wired in by default as the UI/JS framework (`_CoreLayout.cshtml`), `lk-*` classes and
      `--lk-*` tokens used throughout the shared chrome and example pages
- [ ] Cms module — only `Webby.Modules.Cms.Web`'s Home page exists so far, as the reference
      example of the module pattern; posts, pages, categories, tags, and its
      Domain/Shared/Infrastructure projects are still to come
- [ ] Membership module — user profiles, ranking/gamification
- [ ] Seeding mechanism (default admin, demo content)

## 🔧 Database support

| Provider | Package | Notes |
|---|---|---|
| PostgreSQL | `Npgsql.EntityFrameworkCore.PostgreSQL` | Schema-isolated (`security.*`) |
| SQL Server | `Microsoft.EntityFrameworkCore.SqlServer` | Schema-isolated (`security.*`) |
| MySQL | `Pomelo.EntityFrameworkCore.MySql` | Table-prefixed (`security_*`) — no native schema support |
| MariaDB | `Pomelo.EntityFrameworkCore.MySql` | Same provider as MySQL, detected via `ServerVersion` |

> EF Core is pinned to the `9.0.x` line across the whole solution, since Pomelo (MySQL/MariaDB)
> hasn't shipped a release compatible with EF Core 10/11 yet. See `AGENTS.md` before bumping it.

## 🧩 Adding a new module

Forked this repo to build your own SaaS MVC app on top of it? Here's the whole recipe — follow
`Webby.Modules.Security.*` as the worked example throughout.

**1. Create the four sub-projects** under `src/Modules/{Name}/`:

```bash
cd src/Modules
mkdir {Name}
dotnet new classlib    -n Webby.Modules.{Name}.Domain         -o {Name}/Webby.Modules.{Name}.Domain
dotnet new classlib    -n Webby.Modules.{Name}.Shared          -o {Name}/Webby.Modules.{Name}.Shared
dotnet new classlib    -n Webby.Modules.{Name}.Infrastructure  -o {Name}/Webby.Modules.{Name}.Infrastructure
dotnet new razorclasslib -n Webby.Modules.{Name}.Web -o {Name}/Webby.Modules.{Name}.Web --support-pages-and-views true
```

**2. Wire the project references** (never a sibling module — only `Core.*` and your own four):

```bash
cd {Name}
dotnet add Webby.Modules.{Name}.Domain reference ../../../Webby.Core.Shared
dotnet add Webby.Modules.{Name}.Shared reference ../../../Webby.Core.Shared
dotnet add Webby.Modules.{Name}.Infrastructure reference \
  Webby.Modules.{Name}.Domain Webby.Modules.{Name}.Shared \
  ../../../Webby.Core.Data ../../../Webby.Core.Adapter ../../../Webby.Core.Contract ../../../Webby.Core.Shared
dotnet add Webby.Modules.{Name}.Web reference \
  Webby.Modules.{Name}.Domain Webby.Modules.{Name}.Infrastructure Webby.Modules.{Name}.Shared \
  ../../../Webby.Core.Web ../../../Webby.Core.Contract
```

The `.Web` project needs `<FrameworkReference Include="Microsoft.AspNetCore.App" />` and
`<AddRazorSupportForMvc>true</AddRazorSupportForMvc>` (the `razorclasslib` template already adds
both). **Put `Controllers/`, `Views/`, `Models/` directly at the project root — do not nest an
`Areas/{Name}/` folder inside.** The project already *is* one area; `[Area("{Name}")]` on each
controller is what assigns it, and `Webby.Core.Web` already reconfigures view-location lookup for
this flat layout.

**3. Give your `DbContext` a unique schema name**, deriving from the shared base:

```csharp
public class {Name}DbContext : WebbyDbContextBase
{
    protected override string ModuleSchemaName => "{name_lowercase}";
    public {Name}DbContext(DbContextOptions<{Name}DbContext> options) : base(options) { }
    public DbSet<YourEntity> YourEntities => Set<YourEntity>();
}
```

This isolates your tables in the single shared database — schema on Postgres/SQL Server, table
prefix on MySQL/MariaDB — with zero extra code.

**4. Implement `IModule`** in the `.Web` project (register your `DbContext` via `UseWebbyProvider`
and any services, map a **literal area-prefixed route** — not `"{area:exists}/..."`, which would
collide with every other module's area route for any URL that omits segments):

```csharp
public class {Name}Module : IModule
{
    public string Name => "{Name}";

    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        var dbOptions = configuration.GetSection("Database").Get<DatabaseProviderOptions>()!;
        services.AddDbContext<{Name}DbContext>(o =>
            o.UseWebbyProvider(dbOptions, migrationsAssembly: "Webby.Modules.{Name}.Infrastructure"));
        // ...your services
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapControllerRoute(
            name: "{name_lowercase}_area",
            pattern: "{Name}/{controller=Home}/{action=Index}/{id?}",
            defaults: new { area = "{Name}" });
    }
}
```

**5. Register it** — one line each in two places:

```csharp
// src/Webby.Presentation.Web/Program.cs
builder.Services.AddWebbyWebModules(builder.Configuration, new SecurityModule(), new CmsModule(), new {Name}Module());
```

```csharp
// src/Webby.Presentation.Migrator/Program.cs — append to the `modules` list
("{Name}", () => {
    var b = new DbContextOptionsBuilder<{Name}DbContext>();
    b.UseWebbyProvider(dbOptions, migrationsAssembly: "Webby.Modules.{Name}.Infrastructure");
    return new {Name}DbContext(b.Options);
}),
```

Also add a project reference from `Webby.Presentation.Web` to your `.Web` project, and from
`Webby.Presentation.Migrator` to your `.Infrastructure` project.

**6. Register the projects in `src/Webby.slnx`** under a `/Modules/{Name}/` folder:

```bash
cd src
dotnet sln Webby.slnx add Modules/{Name}/Webby.Modules.{Name}.Domain/Webby.Modules.{Name}.Domain.csproj --solution-folder Modules/{Name}
dotnet sln Webby.slnx add Modules/{Name}/Webby.Modules.{Name}.Shared/Webby.Modules.{Name}.Shared.csproj --solution-folder Modules/{Name}
dotnet sln Webby.slnx add Modules/{Name}/Webby.Modules.{Name}.Infrastructure/Webby.Modules.{Name}.Infrastructure.csproj --solution-folder Modules/{Name}
dotnet sln Webby.slnx add Modules/{Name}/Webby.Modules.{Name}.Web/Webby.Modules.{Name}.Web.csproj --solution-folder Modules/{Name}
```

**7. Need something from another module?** Never reference it directly. Define an interface in
`Webby.Core.Contract` (e.g. `IMembershipUserLookup`), have the owning module implement and
register it in its own `RegisterServices`, and have your module take a constructor dependency on
the Core.Contract interface — resolved by DI at runtime, not a compile-time reference.

Full rationale for every rule above — why modules can't reference each other, why one database,
why `SmartEnum<T>` for status columns, the view-location/routing gotchas — is in **[AGENTS.md](./AGENTS.md)**.

## 🤖 Working with an AI coding agent

[`AGENTS.md`](./AGENTS.md) is the single, tool-agnostic rulebook for this repo, named per the
[agents.md](https://agents.md) convention so most coding agents (Claude Code, Cursor, Aider,
Copilot, Codex CLI, Jules, etc.) find it automatically without being pointed at it — it works for
humans too. It lays out the non-negotiable architecture rules, the exact "add a module" recipe,
and why each rule exists, so an agent extends the repo in the grain of the architecture instead of
guessing from scattered examples. A repo-root `.editorconfig` keeps generated code matching this
project's existing style (4-space indent, block-scoped namespaces) without being told.

## 🤝 Contributing

This project is actively evolving — read `AGENTS.md` before adding a module or touching the core
framework layer; it documents the architectural rules that keep modules independent.

## 📄 License

TBD.
