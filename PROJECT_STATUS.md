# Project status

Working log for the user and any AI assistant: what changed, what is still open, what the user wants later, and what must be done by hand.

Keep it current:
- After finishing a piece of work, add a dated entry under **Change log** (newest first) and update the other sections.
- Remove items when they are done.
- Keep entries short; details belong in the code and git history.

---

## Manual steps for the user

Things only the user can do (server, secrets, production data). Remove an item once it is done.

- [ ] **Rotate secrets.** The old production DB password and `Jwt:SecretKey` are in git history.
  - Change both and put them in `appsettings.json` on the server (or in environment variables).
  - Optionally purge them from history with `git filter-repo`.
  - Rotating the JWT key logs everyone out.
- [ ] **Test the migrations on a copy of production first.** Restore a production backup locally, then run `dotnet AdminApi.dll db migrate` against it. `0018` drops columns, so this check matters.
- [ ] **First deployment of the autoshkolla-v2 work**, in this order:
  1. Back up the production DB.
  2. Run `dotnet AdminApi.dll db migrate`.
  3. Copy the build to IIS.
  4. Recycle the app pool.
- [ ] **Create the keys folder.** Create `AdminApi-keys` next to the IIS publish folder and give the app pool identity write access. If it is lost, the SMTP password must be re-entered.
- [ ] **IIS settings for Hangfire.** Set the app pool to Start Mode *AlwaysRunning* and Idle Time-out *0*, and enable *Preload* on the site.
- [ ] **Turn on email sending.** In AdminClient, open Settings → Email (SMTP), re-enter the SMTP password and switch sending on. Then send a test email.
- [ ] **Set the client URL.** Make sure `SiteSettings.ClientUrl` is the public admin-app URL; reset links and welcome emails are built from it.
- [ ] **Disable the old SQL Agent job.** Disable the job that runs `sp_DeactivateExpiredCandidateAccounts`; Hangfire now runs it nightly at 00:05.
- [ ] **Watch the SqlClient upgrade.** After deploying, watch for database errors. `Microsoft.Data.SqlClient` is now 6.1.8 (required by EF Core 10). EF Core 10 also renames SQL parameters, so SQL Server recompiles its cached plans once after the deploy.
- [ ] **Install .NET 10 on the IIS server before deploying the .NET 10 build.**
  - Check the OS first: Windows Server 2016 or newer (2012/R2 only with Extended Security Updates).
  - Install the ASP.NET Core 10 Hosting Bundle, **10.0.16 or later** (older 10.0.x runtimes have CVE-2026-128145), then run `iisreset`.
  - Keep the .NET 8 bundle installed until the new build is confirmed, so rollback is a binary copy.
  - The upgrade itself adds no DB scripts.
  - App pool settings and `web.config` (ANCM V2, in-process) stay the same. Keep `..\AdminApi-keys` untouched and send a test email after the deploy to confirm the keys still decrypt.
  - **Rollback:** the upgrade changes no schema. Copy the previous publish folder back and recycle the pool.
- [ ] **Decide the deploy order.** Ship the v2 work (DB scripts 0002–0018) and the .NET 10 upgrade together, or v2 first on .NET 8 and then .NET 10. Separate deploys give a cleaner rollback point but need an SDK 8 on the build machine again; together is simpler but makes faults harder to isolate.

---

## Open points / known issues

- **No audit trail.** Sensitive actions are not logged anywhere, and neither are failed logins or 403s.
- **No request validation.** Request view-models (e.g. `CandidateCreateRequest`, `AddScheduleEventRequest`) have no `[Required]`/`[StringLength]` annotations.
- **Silent error handling.** Several controllers swallow exceptions with `catch { return Accepted(error) }` and never log them. `CandidatesController` is the reference pattern: `_logger.LogError` plus a clear message. Controllers to check: Schedules, DrivingSessions, AdditionalLessons, Vehicles, DailyReports, Instructors, Exams.
- **Token in `localStorage`.** JWTs are stored there. This is acceptable given Vue's escaping, but an HttpOnly cookie (with CSRF protection) would be stronger.
- **Rate limits under a proxy.** Limits are per IP address, which is correct under plain IIS. Behind a proxy or CDN, `UseForwardedHeaders` is needed.
- **Text dates.** Many date columns are stored as `nvarchar` strings.
- **Logo and favicon upload endpoints are broken and unused.** `Settings/UploadLogo` and `UploadFavicon` write to `Resources/Logo` and `Resources/Favicon`, which are never created, so they return the generic "Ndodhi nje gabim…" error. Left as is because logo and favicon stay static (see decisions); they can be removed in a cleanup.
- **General settings panel is "Së shpejti".** Its form was removed from the UI (user's choice). Title, copyright, logo, favicon and the welcome-email switch can only be changed in `dbo.SiteSettings` until it is rebuilt. `SettingStore.generalSettingsUpdate` / `logoUpload` / `faviconUpload` and the API endpoints behind them are now unused.
- **Hard-coded branding.** The sign-in page has its own copyright text. `certificatePdf.js` hard-codes "Linda", "PRISHTINË" and the address.

## Future wishes (from the user)

- More scheduled jobs on Hangfire, all offered but not chosen yet:
  - lesson reminders for instructors;
  - vehicle registration and instructor licence expiry warnings;
  - "daily report still open" warning;
  - purging old notifications.
- Rebuild the general settings panel with useful fields (proposed, not decided): app address (`ClientUrl`, so reset/welcome links work without editing the DB), school details (name, city, address, phone, contact email) used by the certificate PDF, and the copyright used everywhere. Mesazhi i Mirëseardhjes, Versioni and Lejoni Pyetjet e Shpeshta were unused and are gone from the UI.

## Decisions made

- **Builds and deployment:** .NET 10 (LTS, supported to Nov 2028), SDK pinned to 10.0.100 in `global.json`. Replaces the earlier "stay on SDK 8" decision, because .NET 8 left support on 10 Nov 2026. Deployment is manual: build and copy to IIS, with no git on the server.
- **.NET 10 upgrade choices** (2026-12-13):
  - Built with the .NET 10 SDK, not SDK 11, so the SDK matches the runtime.
  - Swashbuckle 10.x, not 11, because it uses the same Microsoft.OpenApi v2 as ASP.NET Core 10. Output stays OpenAPI 3.0.
  - MailKit stays on 4.x (5.x is a breaking major).
  - Microsoft.Data.SqlClient stays on 6.1.x, as required by EF Core 10. 7.x (smaller publish, no Azure dependency) can be revisited separately.
  - The unused EF providers and `Microsoft.AspNetCore.OpenApi` were removed. Their leftover PostgreSQL-only `HasIdentityOptions` calls in `ModelBuilderExtensions.cs` went too.
  - `Encryption.cs` moved to `Rfc2898DeriveBytes.Pbkdf2` and `RandomNumberGenerator`. The output is byte-identical, so existing password hashes stay valid.
  - `MapStaticAssets` was not adopted: `/Resources` and `/files` hold runtime uploads, which it cannot serve.
  - itext7 stays on 9.5.0; renaming to the `itext` package is optional.
- **Commits:** the user commits everything; an AI never commits unless told to.
- **Old endpoints:** endpoints that were unused but anonymous were kept and locked to SuperAdmin/Admin. The old reset and mail endpoints were later removed.
- **Notification screens:** they live as panels in the Settings page, not as new menu entries, because menu ids differ between databases.
- **Encryption keys:** Data Protection keys live in `..\AdminApi-keys`, next to the publish folder, and are encrypted with machine DPAPI.
- **Expiring candidate accounts:** the nightly Hangfire job calls the existing stored procedure; the logic was not rewritten in C#.
- **Logo and favicon stay static** (2026-12-13, user's choice): the built-in `linda_logo.png` and favicon are kept; uploading them is not offered.

---

## Change log

### 2026-12-13: AdminApi upgraded to .NET 10 (branch `autoshkolla-v2`, not yet deployed)

The breaking changes of .NET 9 and .NET 10 (runtime, ASP.NET Core, EF Core) were reviewed against the code; only the Swagger setup, the package set and `Encryption.cs` needed changes. The separate plan file was deleted once its open items were moved here.

- **Remaining .NET 10 checks run on LocalDB (all pass except two older bugs, one fixed below):**
  - `db baseline` and `db status` on a scratch database work with the full script name.
  - `/hangfire` lists `notifications-dispatch` and `candidate-accounts-expire`.
  - `swagger.json` is OpenAPI 3.0.4 with the Bearer scheme; an endpoint returns 200 with a token and 401 without.
  - Reset password end to end: the email holds the link, the token works once and is cleared, the old password stops working.
  - `MarkRead` on one in-app notification sets `ReadAt` and lowers `UnreadCount`.
  - User photo and question image upload and are served from `/Resources` and `/files`. Logo and favicon fail (older bug; left, since they stay static).
  - `DownloadApplication` returns a valid PDF.
- **Instructor screens fully in Albanian.** `Instructors.vue`, `InstructorForm.vue` and `InstructorDetails.vue` had 15 English texts (status Active/Inactive, snackbar and error messages, validation rules, the "License" heading, the upload hint, the export title). All are Albanian now, reusing the app's existing wording ("Aktiv", "Joaktiv", "E detyrueshme", "U ruajt me sukses"). Build passes; not checked in the browser.
- **`db baseline` fixed (older bug).** DbUp marks every pending script when the given name matches none, which happened for any short name (`0005_etestimi`) or for a script already applied. `DatabaseMigrator` now resolves the name against the pending scripts (short name, with or without `.sql`, or full name) and otherwise stops with exit code 2, marks nothing and lists the pending scripts. Tested on a scratch LocalDB database: typo and already-applied name rejected; short, `.sql` and full names mark exactly up to that script.
  - 11 candidate and vehicle search/paging requests return byte-identical JSON on the .NET 8 and .NET 10 builds.
  - With the database offline, a request returns 500 ProblemDetails with the CORS header and no internal details; the API recovers by itself once the database is back.

- **CORS fix (already broken before the upgrade).** The custom OPTIONS preflight in `Program.cs` did not list `PATCH`, so the browser blocked all 24 `[HttpPatch]` endpoints when called cross-origin. That covers the ETestimi password change and the AdminClient toggles/updates for exams, candidate accounts, candidates and additional lessons. `PATCH` is now allowed.
- **ETestimi exam intro:** the screen now shows the exam's own duration and pass mark (from the API) instead of a fixed "45 minuta / 85%".
- **ETestimi tested end to end on LocalDB:** login, categories, taking and submitting an exam with correct scoring, stats, password change.
- **AdminClient PATCH actions tested in the browser on LocalDB:** 19 of the 20 that the UI calls work (exam categories, exams, questions, candidate accounts, candidates, instructors, additional lessons, menus, menu groups, roles, profile, password change, general settings, logout history). `UpdateUser` failed with 400, the same as on .NET 8 (fixed below). Not reachable from the UI and not tested: `UpdateColorSetting`, `UpdateLandingSetting`, `Exams/UpdateCategory`.
- **Three bugs from before the upgrade fixed (found by the PATCH test):**
  - **User edit:** `Users/UpdateUser` now takes `UserInfo` instead of the `Users` entity, so the form no longer has to send a password. An empty email keeps the stored one.
  - **Additional lesson edit:** `AdditionalLessonForm.vue` loaded the record only when the dialog value changed, but the form is created already open, so it opened empty and saving wiped the instructor and hours. The watch is now `immediate` and waits for the category/instructor lists before filling the form.
  - **Exam pass mark:** `ExamManagement.vue` used `passPercentage`; it now uses the API's `passPercent`, so the column shows the value and edits are saved.
- **`UpdateUser` permissions tightened (user's choice: SuperAdmin and Admin).** The `User` role was removed. An Admin gets 403 when editing a SuperAdmin account or granting the SuperAdmin role; the role is looked up by name because ids differ between databases. `LastUpdatedBy` now comes from the token, not the body. Checked with a 7-case role matrix on LocalDB.
- **Same rules for the other user/role write endpoints (closes the "role escalation through the `User` role" open point).** `CreateUser`, `DeleteSingleUser`, `CreateUserRole`, `UpdateUserRole` and `DeleteSingleRole` now allow only SuperAdmin and Admin. An Admin gets 403 when creating or deleting a SuperAdmin user, or editing or deleting the SuperAdmin role. `AddedBy`/`LastUpdatedBy` come from the token. Also fixed: `UpdateUserRole` used `SingleAsync` for the duplicate-name check, so renaming a role to a new name always failed. Checked with an 18-case role matrix on LocalDB. The `User` role keeps access only to read, profile and upload endpoints.
- **SMTP panel styling.** The "Dërgimi i email-eve aktiv" switch is grey when off (`base-color="grey"`), and "Ruaj" is now the blue primary button and "Dërgo email testues" a filled dark-grey button (was outlined). The general settings button "Përditëso" is now a blue "Ruaj" too, and so is "Ruaj" in the template edit dialog.
- **General settings panel replaced by a "Së shpejti / Kjo pjesë është në ndërtim" notice** (user's choice: the whole panel). Its fields were mostly unused (welcome message, version, FAQ switch never read). Stored values in `dbo.SiteSettings` are unchanged and still used (tab title, footer, favicon, welcome-email switch, email `{{SiteTitle}}`).
- **Test email recipient.** "Dërgo email testues" opens a dialog with the signed-in user's email filled in; it can be changed before sending. `SendTestEmail` takes an optional `{ to }` body (falls back to the caller's email) and rejects addresses without a domain with 400 before connecting to SMTP.

1. **Target and SDK.** Target is `net10.0`; `global.json` pins SDK 10.0.100. The .NET 10 SDK 10.0.405 was installed on the dev machine.
2. **Packages**
   - Updated: EF Core and JwtBearer 10.0.16, Swashbuckle 6.4 → 10.3.1, MailKit 4.6 → 4.18.2.
   - Added direct references to Newtonsoft.Json 13.0.4 and Microsoft.Bcl.Cryptography 10.0.16, to lift vulnerable transitive copies.
   - Removed: the Sqlite, Npgsql, Oracle and Pomelo EF providers and `Microsoft.AspNetCore.OpenApi`.
   - `dotnet list package --vulnerable --include-transitive` is clean.
3. **Code**
   - Swagger setup moved to the Microsoft.OpenApi v2 API (output is still OpenAPI 3.0).
   - Removed the PostgreSQL-only `HasIdentityOptions` calls from the EF seed model; they had no effect on SQL Server.
   - `PasswordHasher` uses `Rfc2898DeriveBytes.Pbkdf2` and `RandomNumberGenerator`. Output is byte-identical, so existing hashes stay valid.
   - The front ends are unchanged.
4. **Verified on LocalDB**
   - The build has 0 errors and no new warnings.
   - `db migrate` succeeded on a fresh database.
   - 24 API smoke checks passed: Swagger, staff and candidate login, role checks, list searches, `ExecuteUpdateAsync`, CORS, 429.
   - The password-reset email was queued.
   - AdminClient was clicked through against the local API.

### 2026-12-12/13 — branch `autoshkolla-v2` (not yet deployed)

1. **Critical security fixes**
   - A bare `[Authorize]` now requires a staff role, so ETestimi candidate tokens are rejected.
   - The startup code that re-promoted `admin@vueadmin.com` is gone.
   - Swagger has no default password.
   - Unused anonymous endpoints are admin-only.
2. **Secrets and build output.** `appsettings*.json` and `publish/` are untracked and git-ignored; `appsettings.Example.json` is the template.
3. **DbUp migrations**
   - Startup SQL was removed from `Program.cs`.
   - Schema scripts live in `AdminApi/Database/Scripts/Migrations` (`0001` baseline … `0018`) and are applied with `dotnet AdminApi.dll db migrate`.
   - The old EF `Migrations/` and `Scripts/` folders were removed.
4. **API hardening**
   - Global exception handling (ProblemDetails).
   - Per-IP rate limiting on login, error log and password reset.
   - The API refuses to start if the JWT key is missing or short.
   - User ids come from the token, not the request.
   - `GetSingleUser` no longer returns password data.
   - Changing your own password requires the current one (`PasswordChange.vue`).
5. **Notification system**
   - `Notifications`, `NotificationTemplates` and `EmailSettings` tables.
   - `INotificationService` and a Hangfire dispatcher with retries.
   - SMTP password encrypted with Data Protection.
   - Settings panels for SMTP, templates and the log, plus a navbar bell.
   - Welcome email on user creation when "Allow welcome email" is on.
6. **Password reset and cleanup**
   - Forgot/reset password flow: one-time link, hashed token, 30-minute expiry.
   - Nightly job for expired candidate accounts.
   - Old `MailService`, mail endpoints, HTML templates and `SiteSettings` email columns removed.

Earlier work (before this log): see git history up to commit `f1764ce`.
