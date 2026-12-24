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
- [ ] **Check production for duplicate candidates before script `0019`.** The same personal number twice in one category makes `0019` stop without changing anything. This query must return no rows; otherwise fix those candidates first:
  ```sql
  SELECT PersonalNumber, CategoryId, COUNT(*) AS Total
  FROM dbo.Candidates
  WHERE PersonalNumber IS NOT NULL AND PersonalNumber <> N''
  GROUP BY PersonalNumber, CategoryId
  HAVING COUNT(*) > 1;
  ```
- [ ] **Set the transmission of every vehicle after deploying.** Instructors see other people's bookings only for vehicles marked *Automatik*; existing vehicles start empty.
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
- [ ] **Decide the deploy order.** Ship the v2 work (DB scripts 0002–0020) and the .NET 10 upgrade together, or v2 first on .NET 8 and then .NET 10. Separate deploys give a cleaner rollback point but need an SDK 8 on the build machine again; together is simpler but makes faults harder to isolate.

---

## Open points / known issues

- **No audit trail.** Sensitive actions are not logged anywhere, and neither are failed logins or 403s.
- **No request validation.** Request view-models (e.g. `CandidateCreateRequest`, `AddScheduleEventRequest`) have no `[Required]`/`[StringLength]` annotations.
- **Silent error handling.** Several controllers swallow exceptions with `catch { return Accepted(error) }` and never log them. `CandidatesController` is the reference pattern: `_logger.LogError` plus a clear message. Controllers to check: Schedules, DrivingSessions, AdditionalLessons, Vehicles, DailyReports, Instructors, Exams.
- **Token in `localStorage`.** JWTs are stored there. This is acceptable given Vue's escaping, but an HttpOnly cookie (with CSRF protection) would be stronger.
- **Rate limits under a proxy.** Limits are per IP address, which is correct under plain IIS. Behind a proxy or CDN, `UseForwardedHeaders` is needed.
- **Text dates.** Many date columns are stored as `nvarchar` strings.
- **Instructors cannot edit their own schedule events.** `Schedules/GetEvents` does not return `addedBy`, so `canEditEvent` in `Schedules.vue` is never true for them. Older than the `main` port.
- **Logo and favicon upload endpoints are broken and unused.** `Settings/UploadLogo` and `UploadFavicon` write to `Resources/Logo` and `Resources/Favicon`, which are never created, so they return the generic "Ndodhi nje gabim…" error. Left as is because logo and favicon stay static (see decisions); they can be removed in a cleanup.
- **General settings panel is "Së shpejti".** Its form was removed from the UI (user's choice). Title, copyright, logo, favicon and the welcome-email switch can only be changed in `dbo.SiteSettings` until it is rebuilt. `SettingStore.generalSettingsUpdate` / `logoUpload` / `faviconUpload` and the API endpoints behind them are now unused.
- **Hard-coded branding.** The sign-in page has its own copyright text. `certificatePdf.js` hard-codes "Linda", "PRISHTINË" and the address.
- **Front-end optional majors left:** ETestimi apexcharts 4→5+ (then `vue3-apexcharts` can leave `~1.10.0`), TypeScript 5→7 (check vue-tsc support first), eslint 10 and eslint-plugin-vue 10, `@vue/tsconfig` 0.9.
  - AdminClient has both `sass` (pinned 1.77.8) and `sass-embedded`; only one is needed.
- **Navbar sidebar styles never applied.** `Navbar.vue` uses `:deep()` in a non-scoped `<style>`, so its 3 `.sidebar-group :deep(...)` rules (group header colour, append icon, item indent) are dead. Vite 8's CSS minifier now warns about them at build time. Making them work changes how the sidebar looks, so it needs the user's call.
- **ETestimi is still mostly template demo code.** The `/form-elements`, `/basic-tables`, `/line-chart`, `/bar-chart`, UI-element and `/blank` routes and their components are TailAdmin demos (they keep apexcharts, flatpickr and dropzone in the bundle). They can be removed once the user decides.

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
- **Dates in AdminClient** (2026-12-22, user's choice): shown and typed as DD/MM/YYYY everywhere, including Excel and PDF; the API and the DB keep `dd.MM.yyyy`. Use `components/common/DateInput.vue` and `utils/date.js` for new date fields.
- **Token lifetime** (2026-12-22): 12 hours for staff, 3 hours for candidates.
- **Automatic vehicles** (2026-12-22): every instructor sees when they are in use (lessons and driving sessions), without the candidate, instructor or notes.
- **One candidate per personal number and category** (2026-12-22): the same person can register again in another category.
- **One field and save-button style in AdminClient** (2026-12-23, user's choice): fields are `outlined` + `compact` (the global defaults, so set no other `density` or variant); the save button is `elevated`, `primary`, "Ruaj".
- **One switch colour in AdminClient** (2026-12-23, user's choice): green (`success`) when on, grey when off. These are the global `VSwitch` defaults, so set no `color` or `base-color` on a switch.
- **One font in AdminClient** (2026-12-23, user's choice): Inter, set by `--font-family` in `App.vue`. Do not set another `font-family` in components. The rest of the Vuetify 3 typography (sizes, weights) stays.
- **One button style in AdminClient** (2026-12-14, user's choice, MenuGroup toolbar is the reference): text buttons are either `outlined` (secondary, cancel/close, export) or `elevated` (main action), default size, 4px corners (`VBtn rounded: 'md'` default). Row and card icon actions are `icon variant="tonal" size="36" rounded="lg"` with a 20px `<v-icon>`, keeping their icon and colour (`secondary` if none). Navbar icons, the dialog-header X, back arrows, calendar chevrons, tabs and the sign-in buttons keep their own style.

---

## Change log

### 2026-12-24: Vuetify password and file inputs in the user dialog (not yet deployed)

- `/users`, "Shto Përdorues": the password uses `v-password-input` like `/password-change`; "Foto e Profilit" uses the same `v-file-input` as the instructor form, with the same type and 5MB checks.
- The photo is uploaded only on "Ruaj" (also in "Ndrysho Përdorues", same dialog); before, it was sent as soon as it was picked.
- Checked: build; create, edit, cancel and a refused save in the browser with a stand-in API. Not checked with a real upload while logged in.

### 2026-12-24: Vuetify password and file inputs in the instructor form (not yet deployed)

- "Fjalëkalimi fillestar" uses `v-password-input` like `/password-change`, with `autocomplete="new-password"` so browsers do not fill in the admin's own saved password.
- "Foto e licensës" uses `v-file-input` instead of a read-only text field, a hidden file input and a button. The photo is checked (type, 5MB) in the form and uploaded only on "Ruaj"; before, it was sent as soon as it was picked. When editing, a hint says if a photo is already saved.
- When the API refuses a save (e.g. the email is already in use), its message is shown and the dialog stays open; before, it showed "U ruajt me sukses" and closed.
- Checked: build; create, edit and refused saves and uploads in the browser with a stand-in API. Not checked with a real upload while logged in.

### 2026-12-24: Profile photo uses `v-file-upload` (not yet deployed)

- `/profile`: the hidden file input is replaced by Vuetify's `v-file-upload`, with the same round preview and "Zgjidh foton" button in its default slot (still no drag and drop, still uploaded only on "Ruaj").
- A wrong file type or a photo over 5MB now shows an error under the photo and keeps "Ruaj" off, instead of a snackbar.
- Checked: build; the page in the browser with a stand-in API, also at phone width. Not checked with a real upload while logged in.

### 2026-12-24: Vuetify password inputs on the password change page (not yet deployed)

- `/password-change` uses `v-password-input` (new in Vuetify 4.4.0) with a show/hide button. Its global defaults in `plugins/vuetify.js` match the other fields (outlined, compact, primary); the button's text is in `plugins/sq.js`.
- The two new passwords are compared while typing: "Fjalëkalimet nuk përputhen" shows under the confirmation and Ruaj stays off; both fields turn green when they match and are valid. This replaces the mismatch snackbar.
- Checked: build; the page in the browser with a stand-in API. Not checked while logged in. Other password fields still use `v-text-field`.

### 2026-12-23: AdminClient uses the Inter font everywhere (not yet deployed)

- `App.vue` already named Inter first, but only Roboto was loaded. Google Fonts now loads Inter, and the `text-*` classes and Vuetify's own default (`--v-font-body`) use `--font-family`. PDFs keep Times New Roman.
- Checked: build; every text on 25 screens and forms (without data) is Inter at 1400px and 375px.
- Inter is wider than Roboto, so labels that no longer fit were shortened (search hints on Vehicle fuel and Instructors, document and driving payment fields in the candidate form, now worded as on the edit page) or their fields widened (Vehicle fuel filters, Candidate accounts and Instructors search). Checked at 1400px and 375px. Still cut on phones, as before Inter: the free-schedule notes label in the candidate form.

### 2026-12-23: Page titles and "Anulo" on the profile and password pages (not yet deployed)

- `/profile` and `/password-change` now have a page title like the other pages.
- `/password-change`: new "Anulo" button that clears the fields, enabled only when something is typed. The form is also cleared after a successful change.
- Checked: build; the page in the browser with a stand-in API. Not checked while logged in.

### 2026-12-23: Profile photo in the sidebar and navbar (not yet deployed)

- Without a photo, the sidebar, navbar and lock dialog show a grey circle with a person icon (was `assets/pp2.png`, now deleted).
- The photo path is kept in `localStorage.profile` from login and updated only when it changes: on "Ruaj" in `/profile`, when users edit themselves on the Users page, or when `/profile` finds a newer one. The sidebar and navbar follow at once, without a new login.
- API: files in `/Resources/Images` are sent with a one-year browser cache. This is safe because every upload gets a new file name.
- Checked: both builds, the cache header on LocalDB, and the navbar and sidebar in the browser with a stand-in API. Not checked while logged in.

### 2026-12-23: Profile photo saved only on "Ruaj" (not yet deployed)

- `/profile`: the photo is picked with a "Zgjidh foton" button next to a round preview (user's choice, no drag and drop). The photo is uploaded only on "Ruaj"; before, it was sent to the server as soon as it was picked. New "Anulo" button restores the last saved values. Both buttons are enabled only when something has changed.
- Wrong file types and photos over 5MB are refused before uploading (same limits as the API).
- Checked: build; the page in the browser with a stand-in API, also at phone width. Not checked with a real upload while logged in.

### 2026-12-23: Paging fixed in Error Log and Browse Log (not yet deployed)

- Both pages now use `v-data-table-server`, so every page can be reached; before, only the first one could. Column sorting is off, because it only sorted the rows of the current page and the API does not support sorting.
- Checked: build; both pages in the browser with 57 stand-in rows (next, last, page size). Not checked with real data while logged in.

### 2026-12-23: CLAUDE.md corrected and AdminClient re-checked on Vuetify 4

- `CLAUDE.md`: AdminClient uses Vuetify 4 (said 3); the router reads the role from the stored profile, not the token.
- Checked: build and `npm audit`; all Vuetify components, props, slots and `update:` events in the templates against the 4.4.0 metadata; the sign-in page in the browser. One bug found (log tables, fixed in the entry above). Logged-in screens were not re-checked.

### 2026-12-23: One switch colour in AdminClient (not yet deployed)

- All six switches are green when on and grey when off (before: mostly blue, and almost white when off). Sizes are unchanged.

### 2026-12-23: Remaining English UI texts translated to Albanian (not yet deployed)

- **AdminClient:** labels, messages, table headers, browser tab titles, Excel/PDF/CSV headers and file names. Vuetify's own texts are in `plugins/sq.js`, because Vuetify ships no Albanian locale.
- **Stored values stay English** (`Automatic`, `Cash`, payment types); `utils/labels.js` translates them for display.
- **Dates:** Chrome has no Albanian date names and falls back to English for `sq-AL`. Month and day names now come from `utils/date.js`, also in the date picker. Notification dates are DD/MM/YYYY.
- **AdminApi:** remaining English messages and generated Daily Report descriptions. Entries already saved keep their old description.
- **DB script `0020`:** translates the default English menu titles; titles changed by an admin are left alone.
- **ETestimi:** image alt texts, two page titles, 404 footer.
- **Checked on LocalDB:** `0020` on a fresh database, the API messages, and the main AdminClient pages. Not checked: exported files opened, the instructor's lesson screen, phone-sized screens, ETestimi in the browser (build only).

### 2026-12-23: One field and save-button style in all AdminClient forms (not yet deployed)

- Every form field is `outlined` and `compact` (40px, like "Emri" in the candidate dialog). `DateInput` follows the same default, and `plugins/vuetify.js` now also has defaults for `VTextarea` and `VFileInput`. Rows in the candidate and additional-lesson dialogs share the same spacing.
- Save buttons are `primary` and say "Ruaj" (were "Regjistro", "Përditëso", "Ndrysho", "Ruaj ndryshimet", often dark grey). Delete confirmations are `error`. "Cancel"/"Close" buttons are now "Anulo"/"Mbyll".
- User, role, menu and menu-group dialogs: footer buttons no longer touch each other or get cut off at the edge.
- Left as is: sign-in and reset-password pages, and actions that are not a plain save ("Konfirmo rikthimin", "Dërgo email testues").
- Checked without the API: build passes; the add/edit forms were rendered and all their visible single-line fields measure 40px. Not checked: loading and saving real data, phone-sized screens.

### 2026-12-23: AdminClient tooltip text is now black (not yet deployed)

- `plugins/vuetify.js`: the theme set a light `surface-variant` but no `on-surface-variant`, so tooltips had light grey text on a near-white background. It is now `#000000`.
- Checked: build passes; a tooltip rendered on the sign-in page has black text. Logged-in screens were not checked.

### 2026-12-22: Features from `main` commit "ndryshimet" ported to v2 (not yet deployed)

- **DB script `0019`:** `Candidates.RegistrationDate` (filled from `DateAdded`) and `AvailableSchedule`, `Vehicles.Transmission` and `SixMonthDate` (registration date + 6 months), and the unique index on personal number + category. Any old unique index on the personal number alone is dropped, because it would block a second category.
- **Candidates:** registration date, notes now saved (the API used to drop them), default address "Prishtinë", payment summary, payment status column and red rows for open balances.
- **Vehicles:** transmission and the 6-month date, calculated by the API.
- **Schedule:** instructors see automatic vehicles in use, masked by the API.
- **Dates:** one typed date field with a picker replaces the separate pickers. The certificate and the contract print the registration date (user's choice for the contract).
- **Users page:** date of birth removed; editing a user no longer clears the stored value (it stays in Profile).
- **Not taken:** `publish/` files, the BASE_URL change, `env.example`, the `web.config` redirect, and the global black-on-hover CSS (the problem does not occur in v2).
- **Checked on LocalDB:** `0019` on a clean upgrade, on a DB that already has the columns, on one with duplicates (stops, changes nothing), and on one with an old unique index or constraint on the personal number (dropped; other indexes kept); 19 API checks; 17 AdminClient screens without errors; candidate, vehicle and driving-session edits saved from the UI; schedule as admin and as instructor; application, contract and certificate PDFs; candidate and vehicle Excel/PDF. Not checked: production data, phone-sized screens.

### 2026-12-14: AdminClient buttons unified (not yet deployed)

- 116 buttons in 30 files restyled to the MenuGroup look: `text`/`tonal` text buttons became `outlined`, `flat` became `elevated`, `small`/`large` sizes dropped; icon actions became tonal 36px squares with 20px icons. Dialog footers (`v-card-actions`) got explicit variants, because Vuetify 4 card actions default buttons to `text`.
- `plugins/vuetify.js`: VBtn default corner `lg` → `md` (4px). `App.vue`: removed the now unused `.action-btn` and `.export-group .v-btn` font rules; dialog footer buttons get 16px side padding.
- Checked: build passes; a scripted check of 20 screens and their add dialogs found all 156 visible buttons in the agreed style.

### 2026-12-14: AdminClient upgraded to Vuetify 4 (phase 3, not yet deployed)

- Vuetify 3.13.8 → 4.4.0. Ran `vuetify-codemods@1.0.6` on `src`, with 147 changes in 30 files:
  - `dense` → `density="compact"`;
  - `align`/`justify` props → utility classes;
  - MD2 → MD3 typography and elevation classes;
  - `item.raw.x` → `item.x` in select `item` slots.
- Typography restored to v3 (user's choice): the MD2 class names the codemod renamed were put back (88 places), and `vuetify-v3-compat.css` defines them, copied from Vuetify 3.13. Their `!important` parts are in the typography layer and the rest in `vuetify-overrides`, matching how v3 resolved them. The same file restores the v3 font size, weight, letter-spacing and line-height of `v-card-title`, `v-alert-title` and `v-list-item-title`, and the `v-btn` text-indent. The only codemod changes left in the templates are grid props and elevation.
- `vite.config.mjs`: a small PostCSS plugin puts all CSS from `src/` into Vuetify's `vuetify-overrides` layer. Without it, Vuetify 4 utility classes (which lost `!important` in v4) lose to any app CSS. For example, `rounded-lg` lost to `.stat-card { border-radius }` and `font-weight-bold` to `.detail-value-inline`.
- The v3 look is kept on purpose (user's choice):
  - New `src/styles/vuetify-v3-compat.css`, imported right after `vuetify/styles`. It holds the official Grid Legacy Mode CSS (negative row margins and column padding), the official full CSS-reset snippet, and the v3 reset rules the snippet misses (`html { overflow-y: scroll }`, which without it makes content 6px wider; `b, strong { font-weight: bolder }`).
  - v3 breakpoints restored via `display.thresholds` in `plugins/vuetify.js`.
  - Buttons and containers need no compat rule, because `App.vue` already forces `text-transform: none` on `.v-btn` and `max-width: 100%` on `.v-container`. Buttons were not uppercase under v3 either.
  - `defaultTheme: 'light'` was already set.
- `vite.config.mjs`: added the official `optimizeDeps.include` fix for overlay z-index in dev mode.
- Checked:
  - Build passes and `npm audit` is clean.
  - In the browser, the sign-in page looks the same as on v3.
  - Measured grid spacing matches v3: 12px default gutter, 4px for `density="compact"`, 50% columns, `.v-row + .v-row` margin. The reset applies.
  - Logged-in screens on LocalDB (email sending switched off during the check, then back on). 23 routes and 14 "add" dialogs were measured against a v3 build of the same code: element positions, sizes, fonts, colours, radii, line heights, plus whether select menus stack above their dialog. All main screens match v3, except field text, which is now fully opaque (accepted by the user).
- Form dialogs brought back to v3 spacing (user's choice). In v4, app CSS always beats Vuetify's component CSS, so app rules that v3 used to override took effect:
  - The six form bodies (candidate, instructor, additional lesson, vehicle, fuel, service) now set `padding: 16px 24px 24px`. That is what v3's dialog rule forced over the app's 20/24/28px values.
  - v4 adds `.v-col` to every column. v3 added it only to columns without a breakpoint size (`md`, `sm`, …). The app's `.v-col` padding rules in CandidateForm, InstructorForm, AdditionalLessonForm and App.vue (mobile dialogs) now use `.v-col:not([class*='v-col--cols-sm'], …md, lg, xl, xxl)`, which matches the same columns as in v3. New CSS aimed at "all columns" can simply use `.v-col`.
  - Checked against the v3 build: all 14 "add" dialogs at 1440px and 375px match v3 position by position. The only remaining difference is the invisible native checkbox `<input>` (`opacity: 0`), which is 5px larger in v4.

### 2026-12-14: Front-end major upgrades (phase 2, not yet deployed)

- Both apps: Vite 5/6 → 8 (Rolldown), `@vitejs/plugin-vue` 6, vue-router 5, pinia 4 with `@vue/devtools-api` 8. No config or code change was needed.
- AdminClient: jspdf 4, jspdf-autotable 5, `unplugin-vue-components` 32, `unplugin-fonts` 2 (1.x does not support Vite 8). The PDF code already used the v5 API.
- ETestimi: vue-tsc 3, npm-run-all2 9, `@vitejs/plugin-vue-jsx` 5, `vite-plugin-vue-devtools` 8.
- ETestimi cleanup (user's choice): removed the unused packages fullcalendar (6), vue-kanban, vuedraggable, vuevectormap, lucide-vue-next, @tailwindcss/forms, @tailwindcss/typography, swiper and jsvectormap. Deleted the unused `src/components/ecommerce/` demo folder, `common/DropdownMenu.vue` and `src/index.d.ts`, and dropped the swiper and jsvectormap CSS imports from `main.ts`. vue-tsc 3 failed on `ecommerce/MonthlyTarget.vue`, which nothing imported. The swiper rules in `main.css` are now dead CSS.
- `npm audit`: 0 findings in both apps. Both builds pass, and ETestimi's type check and lint are clean.
- Checked in the browser without the API: the AdminClient sign-in page, and the ETestimi dashboard, line chart, form elements and date picker, with no console errors. PDF exports and logged-in screens were not checked.
- Added `.claude/launch.json` with dev-server entries for both apps.

### 2026-12-14: Front-end packages updated within their current majors (phase 1, not yet deployed)

- `npm update --save` and `npm audit fix` (no `--force`) in AdminClient and ETestimi. Vue is 3.5.47 in both, and AdminClient has Vuetify 3.13.8.
- ETestimi: `vue3-apexcharts` is pinned to `~1.10.0`, because 1.11.x requires apexcharts 5 and the app is on apexcharts 4.
- Audit findings went from 21 to 7 (AdminClient) and from 35 to 9 (ETestimi). The rest need major upgrades (see open points).
- Both builds pass, and ETestimi's type check and lint are clean. Not checked in the browser.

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
