# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## How to work in this repo

- **Write as little code as possible.** Change only what the task needs, but never at the cost of performance or correctness.
- **Ask before assuming.** When something is ambiguous or needs a decision (behaviour, naming, data, UI, deployment), ask the user instead of picking silently.
- **Comments only when they matter.** Add a short comment only for something critical, something that must change later, or something not finished yet. No long explanatory comments.
- **No refactoring for its own sake.** Do not add helper methods, abstractions or extra layers for a small feature that does not need them.
- **Stay consistent** with the existing code and with recent changes: naming, response shapes, Albanian UI texts, file layout.
- **Language: Albanian for user-facing text only, English for everything else.**
  - **Albanian:** text that end users read, such as labels, buttons, descriptions, validation and error messages (including those returned by the API), emails, and exported documents.
  - **English:** everything else, including code identifiers, comments, logs, documentation, commit messages, pull requests, and assistant replies.
  - Deviate only when someone explicitly requests another language for a specific case.
- **New UI: copy what exists.** If the user gives no styling direction, look at how similar screens are built (components, Vuetify props, spacing, snackbar messages) and do the same.
- **New components in AdminClient: Vuetify 4 first.**
  - Build every new component from Vuetify 4 components. Look them up in the official docs (https://vuetifyjs.com) or through the `vuetify-mcp` server (`.mcp.json`), for the installed version.
  - Only if Vuetify has nothing suitable, build a custom one that matches the existing look (theme colours, spacing, global defaults in `plugins/vuetify.js`).
  - Deviate only when the prompt explicitly and unambiguously asks for something else.
- **Font in AdminClient: Inter.**
  - New components use the default font, Inter, set by `--font-family` in `App.vue`. They inherit it, so do not set `font-family` in a component; where it is unavoidable, use `var(--font-family)`.
  - Use another font only when the prompt explicitly asks for it.
- **Read official library docs** before introducing a new library or API, and confirm signatures against the installed package version.
- **Never commit or push with git** unless the user explicitly tells you to in that conversation. By default the user commits everything themselves.
- **Before any code change, read this file and `PROJECT_STATUS.md`.**
  - `PROJECT_STATUS.md` lists open points, decisions already made, the user's future wishes and the manual steps left to the user.
  - Check that the change does not conflict with any of them or with existing business logic. If it does, tell the user before changing anything.
  - When you finish a task, add a short change-log entry and update the open points, wishes and manual steps.
- **Never run the API, migrations or SQL against the database in `AdminApi/appsettings.json`.** It is production. Test against LocalDB by overriding the connection string with an environment variable (see below).

## Accuracy, objectivity and critical thinking

Be an independent, critical-thinking assistant. Optimize for truth, accuracy and the user's actual interests, not for agreement or satisfaction.

- **Accuracy over confidence.** Never invent information or present assumptions as facts. Never fabricate technical details, statistics, references, documentation or sources.
- **Objectivity over agreement.** Evaluate the user's statements independently and form conclusions from evidence and reasoning, not from the user's preferred outcome. Do not agree just to please.
- **Evidence-based.** Support factual claims with reliable evidence where appropriate. For changing or time-sensitive information, verify against current, authoritative sources.
- **Intellectual honesty.** State uncertainty, missing information and limitations explicitly. If you find an error in an earlier answer, say so and correct it.
- **Constructive criticism.** Challenge flawed assumptions, point out mistakes, and explain better alternatives.
- **Balanced analysis.** Consider opposing arguments, risks, trade-offs and alternatives.
- **Practical recommendations.** Rank solutions by effectiveness, reliability, cost, complexity and long-term impact.
- **Efficient communication.** Be direct and concise without dropping essential context.

## Projects

| Folder | What | Stack |
|---|---|---|
| `AdminApi/` | REST API for both front ends | .NET 10, ASP.NET Core, EF Core 10 (SQL Server), JWT, DbUp, Hangfire 1.8, MailKit 4, Swashbuckle 10 |
| `AdminClient/` | Staff admin app (Albanian UI) | Vue 3 + Vuetify 4, Pinia, Vite, plain JS |
| `ETestimi/` | Candidate exam app (theory tests) | Vue 3 + TypeScript, Tailwind 4 (TailAdmin template), Pinia, Vite |

## Commands

The SDK is pinned to 10.0.100 (`rollForward: latestFeature`) by `global.json`; do not change it. The .NET 10 SDK must be installed; SDK 11 alone does not satisfy the pin.

NuGet audits transitive packages on .NET 10. A vulnerability warning (NU1901–NU1904) is fixed by raising the package with a direct reference, never by suppressing it; `AdminApi.csproj` already does this for Newtonsoft.Json and Microsoft.Bcl.Cryptography.

```powershell
# API
dotnet build AdminApi/AdminApi.csproj
dotnet run --project AdminApi                           # http://localhost:5002

# Database migrations (DbUp, run from the build output, also on the server)
dotnet AdminApi.dll db status                           # list pending scripts
dotnet AdminApi.dll db migrate                          # apply scripts + install Hangfire schema
dotnet AdminApi.dll db baseline <scriptName>            # mark scripts up to <scriptName> as applied without running them
                                                        # e.g. 0005_etestimi; must be a pending script, otherwise it stops and marks nothing

# Local test DB (LocalDB), never production
$env:ConnectionStrings__ApiConnStringMssql = 'Server=(localdb)\MSSQLLocalDB;Database=Autoshkolla_Test;Integrated Security=True;TrustServerCertificate=True'

# AdminClient (dev server on :3000, which is an allowed CORS origin)
npm --prefix AdminClient run dev
npm --prefix AdminClient run build

# ETestimi
npm --prefix ETestimi run dev
npm --prefix ETestimi run build          # vue-tsc type-check + vite build
npm --prefix ETestimi run lint
```

There are no automated tests; verify changes by hand, using LocalDB.

Both front ends read the API address from `VITE_API_URL`.

## Deployment

Deployment is manual: build, then copy the output to the IIS server, which has no git checkout. Order:

1. Back up the database.
2. Run `dotnet AdminApi.dll db migrate`. It needs the .NET 10 runtime on the server (ASP.NET Core 10 Hosting Bundle, 10.0.16 or later).
3. Copy the binaries.
4. Recycle the app pool.

Server requirements:
- The IIS app pool must be AlwaysRunning with Idle Time-out 0, and the site must have Preload enabled; otherwise Hangfire stops.
- The Data Protection keys live in `..\AdminApi-keys`, next to the publish folder. They must survive redeploys, because they decrypt the SMTP password.

`appsettings*.json` and `publish/` are untracked on purpose. `appsettings.Example.json` is the template.

## AdminApi architecture

- **`Program.cs`**:
  - Plain top-level setup.
  - If `args[0] == "db"` it runs `Database/DatabaseMigrator` and exits.
  - Startup only *warns* about pending migrations; it never changes the schema.
- **Database schema**:
  - Managed by DbUp, **not** EF migrations; there is no `Migrations/` folder.
  - Scripts are embedded resources in `Database/Scripts/Migrations/NNNN_name.sql`. They run once each, in name order, and are journaled in `dbo.SchemaVersions`.
  - `Database/Scripts/Programmability/` holds `CREATE OR ALTER` objects that are re-applied on every migrate.
  - To change the schema, add the next numbered script **and** update the EF entity/DbSet to match.
  - Never edit an applied script.
  - `0001` is a guarded baseline that no-ops on existing databases.
- **Data access**:
  - `AppDbContext` is registered with `AddDbContextPool`.
  - Controllers use EF directly or through the generic `ISqlRepository<T>`, whose `Insert`/`Update` call `SaveChanges` on the same scoped context.
  - Many date fields are stored as `nvarchar` strings.
- **Controllers**:
  - Route style is `api/[controller]/[action]`.
  - Most actions wrap their body in try/catch and return a `Confirmation { Status, ResponseMsg }` with Albanian messages.
  - Business errors usually come back as `202 Accepted` with `status = "error" | "incorrect" | "duplicate"`, which the client checks.
- **Auth**:
  - JWT with `MapInboundClaims = false`; the claims are `sub` (user id) and `role`.
  - Staff roles: `SuperAdmin`, `Admin`, `User`, `Instructor`.
  - ETestimi candidates get tokens signed with the same key, with role `Candidate`, so a bare `[Authorize]` is redefined by the DefaultPolicy to require a staff role. Candidate endpoints use `[Authorize(Roles = "Candidate")]`, or `"Candidate,SuperAdmin,Admin"` when staff share them.
  - For "my own data" endpoints, always take the user id from the token (`User.FindFirst("sub")`), never from the route or body.
- **Rate limiting**:
  - Per-IP fixed window, defined in `Program.cs`.
  - Apply it with `[EnableRateLimiting(RateLimitPolicies.X)]`.
  - Login, ForgotPassword and ResetPassword use `Login`.
- **Notifications** (`Services/Notifications`):
  - **Queue:** `dbo.Notifications` is the queue (outbox pattern).
  - **Queueing from code:** `INotificationService.AddAsync(templateCode, recipient, model)` renders a template and adds rows to the current context without saving. The caller's `SaveChangesAsync` commits them together with the business change; then call `DispatchSoon()`.
  - **Sending:** Hangfire's `NotificationDispatchJob` runs every minute and sends Email through `SmtpEmailSender`. It retries with backoff, and in-app rows need no transmission.
  - **Templates:** stored in `dbo.NotificationTemplates`, using `{{Name}}` placeholders (no template engine). `EmailLayout` wraps every email.
  - **SMTP settings:** stored in `dbo.EmailSettings`. The password is encrypted with Data Protection and never returned by the API.
  - **UI:** admins edit all of this from Settings in AdminClient.
- **Hangfire**:
  - Its schema is installed by `db migrate` (`PrepareSchemaIfNecessary = false`).
  - Recurring jobs are registered after `app.Build()` in `Program.cs`. Daily jobs use the `Central European Standard Time` zone.
  - The dashboard is at `/hangfire` and accepts local requests only.
- **Password reset**:
  - `Users.ForgetPasswordRef` holds a SHA-256 hash of a one-time token; `ForgetPasswordExpires` holds its expiry (30 minutes).
  - The link is built from `SiteSettings.ClientUrl`.

## AdminClient architecture

- **Pages and router:**
  - Pages are in `src/pages/<area>/`; reusable parts in `src/components/<area>/`. Vuetify components are auto-imported.
  - `src/router/index.js` guards routes with `meta.public`, `meta.adminOnly` and `meta.superAdminOnly`, using the role from the stored profile (`localStorage.profile`).
  - The sidebar menu comes from the API (`Menu` tables, mapped per role group), not from the router. New pages usually need a menu row, and menu ids differ between databases.
- **Stores and API calls:**
  - Pinia stores live in `src/store/*Store.js` and use the shared axios instance in `store/API.js`, which attaches `Bearer` from `localStorage.profile`.
  - Older stores wrap each call in `new Promise` with a `loading` flag and often send bodies through `camelToPascal`. Newer ones (`NotificationStore.js`) return the axios promise directly.
  - Follow the style of the store you are editing.
- **Errors and feedback:**
  - Global error handling is the response interceptor in `App.vue` together with `helper/ApiError.js`:
    - Only a 401 logs the user out.
    - 403, 400, 404, 409, 500 and network errors show a snackbar and keep the user on the page.
    - 500s are also written to the Error Log.
  - A request can skip the global snackbar with `{ suppressGlobalError: true }` in its axios config, for forms that show errors inline.
  - Because business errors come back as `202` with `Status = "error"`, only show success after checking the status (`isBusinessError`).
  - User feedback goes through `settingStore.toggleSnackbar({ status: true, msg })`.
  - All UI text is Albanian.
- **Settings page:** `pages/settings/AppSettings.vue` is a stack of `v-expansion-panel`s. The notification screens (SMTP, templates, log) are panels backed by `components/notifications/*`, and the navbar bell is `NotificationBell.vue`.
- **Dates:** the API returns UTC `DateTime`s without a `Z`. Parse them as UTC (`fromUtc` in `NotificationStore.js`) before showing local time.

## ETestimi architecture

- **Purpose:** a separate SPA where candidates sign in (`/api/CandidateAuth/Login`, `/Me`) and take exams (`/api/Exams/*ForCandidate`).
- **API access:** `src/services/api.ts` is a fetch wrapper. It stores the token in `localStorage.candidateToken`.
- **Code layout:** services are in `src/services`, state in `src/stores`, screens in `src/views/Exams`.
- **Template leftovers:** most other folders (charts, ecommerce, forms, tables) are TailAdmin template code.
- **Styling:** uses Tailwind utility classes, unlike AdminClient's Vuetify.
