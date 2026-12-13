# Service Desk — Daily Learning Log

.NET 10 · ASP.NET Core · React · TypeScript · SQL Server 2022

## Study roadmap

- [x] 1. Application setup — working application; persistence checks completed
- [ ] 2. ASP.NET Core — controllers, services, routing and dependency injection
- [ ] 3. EF Core and SQL — migrations, relationships, LINQ and joins
- [ ] 4. React fundamentals — components, props, state and hooks
- [ ] 5. State management — Context, reducers and Redux Toolkit
- [ ] 6. Debugging — ten practical debugging exercises
- [ ] 7. Independent development — implement new functionality independently
- [ ] 8. CI/CD — GitHub Actions build pipeline and deployment fundamentals

Progress: 1/8 (12.5%).

---

## Day 1 — Tuesday, 24 November 2026

### Outcome
The Service Desk application builds and runs locally. The learner configured the development environment, resolved backend and frontend compilation problems, and began functional smoke testing. Database persistence testing and CI execution have since been confirmed successful by the learner.

### 1. Development environment and SDK management
- Installed Visual Studio 2026 alongside Visual Studio 2022; investigated a Visual C++ Redistributable installation warning (final resolution not confirmed).
- Installed .NET 10 SDK and EF Core CLI; retained SQL Server 2022, Node.js 24.18.0 and npm 11.16.
- Learned the distinction between SDK, runtime and target framework (`net10.0`).
- Observed SDK 11.0.100 being selected by default; configured project-specific SDK selection using `global.json`, `rollForward: latestFeature` and `allowPrerelease: false` as advised. Subsequent output showed a .NET 10 SDK selection.
- Multiple SDKs can coexist; SDK selection and package version selection are independent.

### 2. PowerShell automation
Reviewed `setup.ps1` and its invocation:
```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\setup.ps1
```
- `-NoProfile` avoids loading personal profile scripts; `-File` executes the specified script.
- `ExecutionPolicy Bypass` affects script execution policy, not administrator privileges, authentication or SQL permissions.
- `$ErrorActionPreference = 'Stop'` stops on PowerShell errors; `$LASTEXITCODE` checks native command outcomes.
- `Check-Exit` throws when a native command returns a nonzero exit code.
- `$PSScriptRoot`, `Set-Location`, `Push-Location`, `Pop-Location` and `try/finally` control working directories and cleanup.
- `$env:` sets process environment variables inherited by child processes.
- Setup sequence: restore NuGet packages, generate migration if needed, apply database migrations, install npm dependencies, build React into API `wwwroot`.
- Proposed improvement: explicit `dotnet build --no-restore` after restore to surface compiler errors before migrations. Whether added locally is unconfirmed.

### 3. Configuration and authentication
- Configured local development User Secrets using `dotnet user-secrets init`, `set` and `list`.
- `UserSecretsId` associates the project with a secrets file outside source control; the ID itself is not confidential.
- User Secrets are plaintext local development storage, not a production secret vault.
- `ConnectionStrings:ServiceDesk` is a hierarchical configuration key; `GetConnectionString("ServiceDesk")` resolves it regardless of provider.
- Configuration precedence: defaults, environment-specific settings, development User Secrets, environment variables and command-line overrides.
- Development environment variables ensure the standalone setup process can load development configuration.
- JSON requires escaped backslashes; PowerShell connection strings use a single backslash for named SQL instances.
- Windows Authentication uses the process identity; SQL Authentication uses a SQL login. Neither is bypassed by PowerShell.
- `TrustServerCertificate=True` skips certificate validation, not authentication; suitable for this local setup, not a production default.
- Discussed least privilege, separate migration and runtime identities, managed identities and production secret stores.

### 4. NuGet and backend build troubleshooting
- Error CS0200 in generated OpenAPI XML comment support: assignment to read-only `IOpenApiMediaType.Example`.
- Observed direct references to ASP.NET Core OpenAPI 10.0.0 and Microsoft.OpenApi 3.11.1. The latter introduces incompatible APIs for the generated code.
- Recommended compatible 2.x OpenAPI package; exact final installed version was not shown, but setup subsequently progressed past backend compilation.
- `dotnet restore` resolves dependency constraints and compatible framework assets; it does not compile code or guarantee API-level compatibility.
- `dotnet build` checks compilation. Restore success does not imply build success.
- Direct versus transitive dependencies, semantic versioning and major-version breaking changes.
- Useful commands: `dotnet list package --include-transitive`, `Select-String`, `Get-Content`, `dotnet clean`, `dotnet restore`, `dotnet build`.
- Additional PKCS 11.0.0 reference noticed; its origin and necessity remain unconfirmed. Review dependency vulnerabilities and requirements later rather than changing unrelated packages blindly.

### 5. EF Core and database setup
- `dotnet ef migrations add InitialCreate` generates schema-change code; `dotnet ef database update` applies it to SQL Server.
- Migration history tracks applied migrations; sufficient authenticated permissions are required.
- Setup advanced past database migration/update and the running UI displayed persisted/seeded records; database persistence testing has since been confirmed complete.

### 6. Frontend build and Redux troubleshooting
- `npm.cmd install` installs dependencies; npm reported zero known vulnerabilities at that time.
- `npm.cmd run build` executes `tsc --noEmit && vite build`. Type checking must succeed before bundling.
- TS2339: generic Redux `Action` did not guarantee a `payload` property. This was an unintended implementation defect, not a planned lab.
- Fixed via type narrowing: `'payload' in action && typeof action.payload === 'string'` before accessing the payload.
- Reformatted `src/features/tickets.ts` with meaningful variable names, readable multiline functions and comments.
- `createAsyncThunk` produces pending, fulfilled and rejected lifecycle actions.
- Pending clears old errors and sets busy; fulfilled clears busy; rejected clears busy and stores the error. Specific `addCase` reducers update ticket data; matching `addMatcher` reducers also run.
- Shared `busy`/`error` state has limitations when multiple requests overlap. Potential future improvement: per-operation state, request tracking or RTK Query.
- Visual Studio format document shortcut: Ctrl+K, Ctrl+D.

### 7. Smoke testing and observations
- Application launches successfully and displays ticket queue, dashboard counts and details.
- Screenshots and learner report show ticket #4 created, deleted and replaced by newly created ticket #5.
- Ticket #4 appeared between #1 and #2, not beneath #3. Original source confirms sorting by descending `UpdatedAt` in both `TicketService.ListAsync` and `App.tsx`; Redux inserts new items at the beginning. Exact local timestamps and operations to be investigated next session.
- SQL Server identity values normally advance rather than reuse deleted values. Verify actual column metadata and records next session.
- Other individual CRUD/filter/comment smoke results were not separately recorded.
- Completed: database persistence smoke testing, as confirmed by the learner.

### Key takeaways
1. Automate repeatable setup tasks, but fail early and surface meaningful errors.
2. SDK selection, framework compatibility, package resolution, compilation and runtime behaviour are distinct.
3. Keep machine-specific and sensitive configuration outside tracked source files.
4. Resolve dependency conflicts with targeted changes rather than indiscriminate upgrades.
5. Use TypeScript type narrowing rather than suppressing errors with `any`.
6. Establish a working baseline before deliberate debugging exercises.

### 8. Git, GitHub and CI introduction (follow-up)
- Reviewed the original `.gitignore`: excluded .NET build outputs, npm dependencies, generated frontend assets and Visual Studio local files. Discussed additional safeguards for local configuration, database files and logs.
- Learned that `.gitignore` does not untrack previously committed files; reviewed staging and the importance of checking for secrets before committing.
- Covered `git init -b main`, `git status`, `git add`, `git diff --cached`, `git commit`, `git remote -v` and `git push -u origin main`.
- Encountered `remote: Repository not found` when pushing to GitHub. Credential Manager had another account cached and did not prompt for authentication.
- Resolved the GitHub account/access issue; learner confirmed all good after guidance on adding a personal account without deleting the other account.
- Reviewed `git credential-manager github login`, `git credential-manager github list`, username-qualified HTTPS remote URLs and repository-local commit identity. Exact commands ultimately used were not independently verified.
- Distinguished commit author identity from GitHub authentication and repository authorization; local Git configuration overrides global settings.
- Introduced GitHub Actions CI: push, pull request and manual triggers; runners, jobs, steps, `uses`, `run`, least-privilege permissions, SDK selection through `global.json`, npm caching and `npm ci` versus `npm install`.
- Proposed a build-validation workflow: checkout, configure .NET and Node, restore packages, install frontend dependencies, type-check, build React and build the .NET solution in Release mode. CI does not need the local database or User Secrets for compilation.
- Discussed `main`, `develop` and feature branches, pull requests and the distinction between CI validation and CD deployment.
- Status: GitHub push/authentication issue resolved per learner report. Successful GitHub Actions CI execution confirmed by the learner. Development branch creation has not been separately confirmed. Stage 8 is introduced, not completed.

## Next session — planned follow-up
- Investigate ticket ordering: compare SQL `UpdatedAt`, backend LINQ ordering, Redux updates and frontend sorting.
- Investigate SQL identity columns and why deletion does not reuse ticket IDs.
- Begin Stage 2: ASP.NET Core, tracing a ticket request through the application.

### Completion update — 25 November 2026
- GitHub Actions CI pipeline: successful execution confirmed.
- Database persistence smoke test: completed, confirmed by learner.
- Outstanding investigations: ticket ordering and SQL Server identity column behaviour.
- Next learning stage: ASP.NET Core fundamentals after the investigations.

### Git follow-up — Wednesday, 25 November 2026
- Confirmed `develop` branch, documentation pull request #1 into `main`, and subsequent local/remote branch synchronisation at commit `20443c2`.
- `git switch` and `git status` compare local references; they do not fetch live remote changes. `origin/main` represents the last known remote state.
- `git fetch` updates remote-tracking references without integrating changes into the working branch; `git pull` fetches and integrates them.
- A fast-forward moves a branch pointer without creating a new merge commit. Pushing an existing commit to `develop` triggered CI even though no additional pull request was created and no new commit objects needed uploading.
- Practised documentation-only PR descriptions, Conventional Commits (`docs:`), and synchronising `main` back into `develop`.

---

## Day 2 — Friday, 27 November 2026

### Outcome
Investigated ticket ordering across SQL Server, EF Core, Redux and React. Reproduced the behaviour and isolated the role of frontend sorting using a controlled experiment. Confirmed the current development branch was `develop`.

### 1. Reproduction and SQL ordering
- Newly created tickets appear at the top of the queue.
- Editing ticket #3's priority brought it to the top; editing only ticket #5's description also brought it to the top. This isolated editing rather than priority as the relevant behaviour.
- SSMS returned records in ascending ID order even without an explicit sort, including after edits. This observed order is not guaranteed: SQL queries require `ORDER BY` to guarantee result ordering. A clustered index may explain the observed order; actual index metadata has not yet been confirmed.
- Compared the concepts of `ORDER BY Id ASC`, `ORDER BY Id DESC` and `ORDER BY UpdatedAt DESC`.

### 2. Backend LINQ and deferred execution
Located the actual list query:
```csharp
return (await query.OrderByDescending(t => t.UpdatedAt)
    .ToListAsync(ct)).Select(Map).ToList();
```
- `OrderByDescending` orders by the key selected by the lambda expression (`UpdatedAt`), newest first.
- `ToListAsync(ct)` executes and materialises the EF Core query; prior query construction is deferred. `ct` is a cancellation token.
- The SQL equivalent includes `ORDER BY UpdatedAt DESC` (actual SQL may also contain joins and filters).
- `Select(Map)` transforms materialised entities into response objects in application memory; `ToList()` materialises the mapped sequence.
- The list query is used when retrieving the collection, not automatically after every ticket edit.

### 3. Visual Studio solution and frontend source
- The original `.sln` registers only `ServiceDesk.Api`; the standalone Vite `ServiceDesk.Client` folder is not a solution project.
- Entire Solution search found generated JavaScript in `wwwroot`, not the original React source. Restrict Find in Files to `ServiceDesk.Client/src` and `*.ts;*.tsx`, or search using PowerShell:
```powershell
Get-ChildItem .\ServiceDesk.Client\src -Recurse -File |
    Select-String -SimpleMatch '.sort('
```
- Discussed Folder View, a future `.esproj` integration and using VS Code as alternatives. No solution restructuring was requested.
- Reviewed transpilation, bundling, minification, tree shaking and asset hashing. Edit source files rather than generated `wwwroot` assets.
- Reformatted `App.tsx` into readable sections: Redux, Context, local state, effects, derived data, handlers and JSX. Extracted named handlers without intentionally changing behaviour.

### 4. Controlled experiment: disable frontend sorting
- Commented out the `App.tsx` `.sort()` comparator. Initial test still showed the old behaviour despite a frontend build and hard refresh; precise cause of that initial discrepancy was not established.
- Used a temporary heading change to verify that modified frontend code was actually being served. Learner confirmed the heading change appeared after guidance on using Vite development mode.
- `npm.cmd run dev` provides Vite's development server (normally port 5173), hot module replacement and API proxying to the ASP.NET Core backend on port 5080. `npm.cmd run build` generates static assets in API `wwwroot`; .NET Hot Reload is distinct from Vite HMR.
- Confirmed experimentally: with frontend sorting disabled, editing bottom ticket #6 left it at the bottom. Clicking Refresh moved it to the top. This matched the predicted behaviour once the modified frontend was running.

### 5. Redux state versus displayed data
- Initial load uses `useEffect` to dispatch `loadTickets()`; Refresh dispatches the same thunk. `api.list()` sends a GET request, the backend sorts the collection, and `loadTickets.fulfilled` replaces `state.items` with the returned collection.
- Editing dispatches `saveTicket`, calls `api.update`, and receives the updated ticket rather than the whole collection. `findIndex` locates the record and `state.items[index] = action.payload` replaces it without changing its array position.
- Creating a ticket inserts the returned record into Redux using `unshift()` when it does not already exist.
- `App.tsx` derives the visible collection using `useMemo`, `filter()` and `.sort()`. The comparator sorts `updatedAt` strings descending:
```typescript
.sort((firstTicket, secondTicket) =>
    secondTicket.updatedAt.localeCompare(firstTicket.updatedAt)
)
```
- A comparator returns a negative number, zero or a positive number to control relative ordering. String timestamp comparison assumes consistent chronological string formatting; parsed timestamp comparison is an alternative when formats or offsets differ.
- `sort()` mutates its input array; `filter()` creates a new array first, so the component is not directly sorting the Redux array. `push()` and `unshift()` mutate arrays; Redux Toolkit's Immer permits mutation-like updates inside reducers.
- Frontend sorting reorders data already available locally. Refresh synchronises with server data, including changes made by other agents. A full GET solely to correct local ordering is avoidable in this architecture.

---

## Day 3 — Sunday, 29 November 2026

### Business requirements and architecture: ticket ordering
- Questioned whether recently edited tickets should move to the top at all, rather than treating the existing implementation as a requirement.
- Established that `UpdatedAt DESC` was an intentional original design assumption (recent activity first), not an explicitly supplied stakeholder requirement. `CreatedAt DESC` would highlight newly created tickets without moving older tickets merely because they were edited. Other valid criteria include ID, priority, oldest outstanding request and SLA deadline.
- Compared two designs: refetch the entire backend-sorted list after each save (simpler client state and fresher server snapshot, but an extra API request and list query), versus updating local Redux state using the save response and deriving sorted UI data (fewer requests, more client state logic).
- Identified that `unshift()` is not necessary for display ordering when frontend sorting is enabled and timestamps are distinct; `push()` would also insert the record and the sort would determine its visible position. Insertion into Redux remains necessary in the current incremental-update design.
- SQL Server tables are not ordered arrays or spreadsheets. Identity values and physical record placement do not define the required display order; explicitly order by the desired business criterion.
- Discussed a possible future feature: configurable ticket ordering with acceptance criteria covering default sort, available options, updates after saves and retaining the user's selection. Deferred to independent development.
- Decision: retain current ticket ordering and architecture for now; no functional redesign requested.

### Current progress and next actions (29 November)
- [x] Working application, database persistence, GitHub CI and branch synchronisation.
- [x] Reproduce and explain ticket ordering, backend/frontend sorting, Redux replacement and Refresh behaviour.
- [x] Discuss business rationale and architectural trade-offs; retain current behaviour.
- [ ] Verify original heading and frontend `.sort()` have been restored after experimentation (not explicitly confirmed).
- [ ] Locate where `UpdatedAt` is assigned during creation, editing, status changes and comments; confirm its source.
- [ ] Investigate SQL Server identity metadata and ID gaps practically in SSMS.
- [ ] Begin Stage 2 — ASP.NET Core fundamentals, tracing a complete Create Ticket operation with breakpoints.
- [ ] Later: configurable sorting as a Stage 7 exercise.

Roadmap remains **1/8 stages complete (12.5%)**. Topics from later stages have been introduced, not completed. Ticket ordering behaviour is explained; timestamp assignment and identity investigation remain outstanding.

### Git follow-up — 29 November 2026
- Accidentally staged all eligible changes with `git add .`. Reviewed `git restore --staged .` to unstage without losing working-tree edits, then selective staging and `git diff --cached --stat` before committing.
- Created a separate `docs/Git_Learning.md` reference and confirmed it was pushed to `develop`.
- Revisited local branches, local remote-tracking references (`origin/main`, `origin/develop`) and actual branches on GitHub. `git status` does not contact GitHub; `git fetch` refreshes remote-tracking references. `git branch -vv`, `git branch -r` and `git ls-remote --heads origin` help inspect the distinctions.

---

## Day 4 — Monday, 30 November 2026

### 1. Timestamp assignment and service-layer business logic
- Inspected the creation and update flow. `CreateAsync` assigns `CreatedAt = DateTime.UtcNow` and invokes the shared `Apply` method, which assigns `UpdatedAt = DateTime.UtcNow`. These two calls can differ slightly. Before assignment, a non-nullable `DateTime` without an initializer has the default `DateTime.MinValue`.
- `Apply` also handles shared input assignments and trimming, illustrating code reuse and the DRY principle. Editing preserves `CreatedAt`; editing, status changes and comments update `UpdatedAt`. A comment counts as ticket activity under the chosen sorting requirement.
- The ASP.NET Core service generates timestamps before EF Core persists them; SQL Server is not the generator in this implementation. `DateTime.Now` uses the application host's local time, while `DateTime.UtcNow` uses UTC. Store consistent UTC values and convert for display where needed.
- SQL Server can generate times using `GETDATE()`, `GETUTCDATE()` or `SYSUTCDATETIME()`. A database default can populate a creation timestamp on insertion but does not automatically update it on later modifications. Triggers or other explicit mechanisms can maintain update timestamps.

### 2. Direct SQL updates versus application updates
- Predicted correctly that a direct SQL `UPDATE` of Description changes the stored data without changing `UpdatedAt` in the current design. Initially expected the ticket to move to the top after Refresh; corrected this after distinguishing changed data from the timestamp used by `ORDER BY UpdatedAt DESC`.
- Redux `unshift()` runs after a successful create response and affects only the browser's local array. It does not control database insertion or storage order. SQL Server query result order is controlled by explicit `ORDER BY`; SSMS grid position is not physical storage position.
- Refresh fetches and replaces the entire collection. A direct SQL description update alone does not move the ticket up due to recency; assigning a newer `UpdatedAt` as well would change its position after Refresh.
- Direct database writes bypass application validation and service-layer rules, although database constraints still apply. Discussed restricting production write access and separating database persistence, business logic, client state and presentation.
- SQL examples were discussed; execution of the direct-update exercise was not explicitly confirmed.

### 3. SQL timestamp precision and types
- Examined the observed timestamp `2026-11-24 13:50:56.3402901`. The final seven digits represent fractional seconds, not custom application data or a special consequence of UTC.
- EF Core's SQL Server provider normally maps `DateTime` to `datetime2(7)`, which supports 100-nanosecond increments; representational precision is not the same as actual clock accuracy. `DateTime.Now` and `UtcNow` have the same representational precision.
- Compared `date`, `smalldatetime`, `datetime`, `datetime2` and `datetimeoffset`. Formatting a timestamp using `fff` or `fffffff` changes display, not stored data. `datetime2` does not retain the timezone offset.
- SQL Server does not automatically supply per-row creation and modification dates. Discussed defaults, triggers, temporal tables and `rowversion` (the deprecated `timestamp` synonym is not a date/time value).
- Reviewed querying `INFORMATION_SCHEMA.COLUMNS` to inspect data type, precision and defaults. Actual metadata query results were not reported.

### 4. SQL Server identity investigation — completed
- Executed read-only SSMS queries. Learner reported `IDENT_CURRENT('dbo.Tickets') = 9`, `MAX(Id) = 9`, `COUNT(*) = 8`. These are consistent with the earlier deletion of ticket #4; exact remaining ID list was not separately reported.
- Distinguished primary keys (uniqueness/identification) from identity columns (automatic numerical value generation) and foreign keys (relationships).
- Reviewed `IDENTITY(1,1)` (seed and increment), migration annotation `SqlServer:Identity`, and the `sys.identity_columns` metadata query. With increment 1 and no intervening allocations or reseeding, the expected next identity is 10.
- Deletion does not reset the identity counter. Gaps may also arise from failed inserts, rollbacks and identity caching. Primary keys are identifiers, not row numbers; reusing old IDs risks confusing historical references.
- EF Core conventions recognise `Id` or entity-name-plus-`Id` as primary keys and normally configure non-composite integer primary keys for generated values on insertion. The SQL Server provider implements this as identity by default. Migrations reflect the model configuration rather than independently deciding it.
- Compared conventions, data annotations (`Key`, `DatabaseGenerated`) and Fluent API (`HasKey`, `UseIdentityColumn`). Explicit Fluent API generally overrides annotations, which override conventions.
- Conclusion: both initial smoke-test observations (ticket ordering and skipped deleted ID) are explained, not defects.

### Current progress and next actions — 30 November
- [x] Application setup, functional smoke testing, persistence, GitHub push and CI validation.
- [x] Ticket ordering, local state updates, Refresh and sorting requirements investigated.
- [x] Timestamp assignment, UTC, fractional precision and direct SQL update behaviour understood.
- [x] Identity column investigation and EF Core convention concepts completed.
- [x] Git reference created and pushed to develop (learner confirmed).
- [ ] Verify restoration of original heading, sorting and removal of temporary debug messages; rebuild and smoke-test reformatted `App.tsx`.
- [ ] Commit `App.tsx` separately using `refactor:` and commit this log using `docs:`; push both to develop and verify CI. These actions are planned, not yet confirmed.
- [ ] Start Stage 2 with `Program.cs`, dependency registration, lifetimes, middleware, controllers/routing, DTOs/validation, services/interfaces/SOLID, async/cancellation, errors and end-to-end breakpoint tracing.
- [ ] Later: configurable sorting during Stage 7; deeper EF Core and SQL work during Stage 3; CI/CD testing and deployment during Stage 8.

Roadmap: **1/8 stages completed (12.5%)**. Preliminary investigations are complete; Stage 2 has started (see continuation below). No sorting redesign or schema change is required.


### 5. Git line-ending policy
- Encountered the warning that LF would be replaced by CRLF in the working copy of the Markdown log. Distinguished LF (`\n`) and CRLF (`\r\n`) and repository storage from working-tree representation.
- Reviewed a proposed repository-wide `.gitattributes` policy (`* text=auto eol=lf`, with CRLF exceptions for `.bat` and `.cmd`), local `core.autocrlf false`, and `git add --renormalize .`. Renormalisation reapplies clean filters to tracked files, implies `--update`, and may stage unrelated tracked edits. `git ls-files --eol` shows index and working-tree line endings and attributes. Actual policy commit not explicitly confirmed; see Git_Learning.md.

### 6. Stage 2 — application startup and Program.cs refactoring
- Reorganised the supplied Program.cs into builder creation, service registration, Build, request pipeline, endpoint mapping and Run. Expanded inline lambdas and conditional blocks, added explanatory comments and replaced literal 404 with `StatusCodes.Status404NotFound`. Intended behaviour unchanged.
- C# top-level statements provide a compiler-generated entry point and an implicit `string[] args` containing application command-line arguments. `var` is compile-time type inference, not dynamic typing. `WebApplication.CreateBuilder(args)` returns `WebApplicationBuilder` and configures hosting, configuration, logging and DI defaults; it does not start listening for requests.
- Examined `builder.Services`, `Configuration`, `Environment`, `Logging` and `WebHost`. `Build()` constructs the configured application; endpoint and middleware configuration precede `Run()`.
- Default application configuration precedence (highest first): command-line arguments, environment variables, Development User Secrets, environment-specific appsettings, base appsettings. `GetConnectionString("ServiceDesk")` reads `ConnectionStrings:ServiceDesk`. Avoid hardcoded credentials and printing secrets.
- Practised startup diagnostics using `Console.WriteLine` for application name, environment, content/web roots, argument count and whether a connection string is configured. Backend console output is distinct from browser JavaScript console output. Learner confirmed the exercise was resolved; exact printed values were not supplied. Remove temporary diagnostic statements before committing.

### 7. Visual Studio development workflow
- Saving Program.cs while the app was running triggered an unsupported Hot Reload change. Distinguish saving source, building, rebuilding (clean and compile), applying supported Hot Reload edits, and restarting to rerun startup logic. Stop, save, build and restart for startup configuration changes. The screenshot alone did not establish a compiler error.
- Visual Studio Output dropdown lacked Debug; integrated terminal with `dotnet run --project ServiceDesk.Api` provided a direct way to inspect backend logs. `Ctrl+C` stops a terminal-hosted app. `F5` launches with debugging; `Ctrl+F5` launches without it.
- Learner confirmed disabling the Web Projects option that closes the browser when debugging stops solved the Chrome session/tab closure problem. Discussed `launchBrowser: false` as an alternative, not a required project change.
- Changed the ASP.NET Core runtime console preference to integrated terminal rather than external console; learner expressed relief after the change. This is an IDE preference, not a source-code change.

### 8. Dependency injection — introduction and practical experiment
- A dependency is an object required by another component. ServiceDesk dependency chain: TicketsController → ITicketService (implemented by TicketService) → ServiceDeskDbContext → SQL Server. Constructor injection supplies dependencies from outside the consuming class instead of constructing them internally.
- `AddScoped<ITicketService, TicketService>()` registers an interface-to-implementation mapping; one resolved instance is reused per DI scope, typically one HTTP request. `AddDbContext` uses scoped lifetime by default. Registration and resolution are distinct; interfaces allow substitution and support lower coupling and testing. DI and the Dependency Inversion Principle are related but distinct.
- Deliberately commented out `builder.Services.AddScoped<ITicketService, TicketService>();`. Learner observed: build succeeded, app started, GET tickets failed with HTTP 500. Backend logged `System.InvalidOperationException: Unable to resolve service for type 'ServiceDesk.Api.Services.ITicketService' while attempting to activate 'ServiceDesk.Api.Controllers.TicketsController'.`
- Explained why valid C# compiles despite missing runtime registration. Controller activation occurs when needed for a request in this configuration. Some other DI configuration failures may be caught by startup validation. `UseExceptionHandler()` handles unhandled request exceptions; `AddProblemDetails()` registers support for standard error responses.
- Restore the registration and verify successful ticket loading before committing. Restoration was requested but not explicitly confirmed.

### End-of-session handover — 30 November
- Stage 2 is in progress; overall roadmap remains 1/8 completed (12.5%).
- Covered top-level statements, builder, configuration, startup diagnostics, DI fundamentals and runtime missing-registration experiment.
- Next session: inspect actual class declarations and constructors in `ITicketService.cs`, `TicketService.cs`, `TicketsController.cs`; trace nested dependency resolution, primary constructors and then experiment with Singleton, Scoped and Transient lifetimes. Continue middleware, endpoints, DTOs, validation, service logic, SOLID, async/cancellation and request tracing afterward.
- Before closing: check Program.cs registration restored, remove temporary prints, build and smoke-test, commit Program.cs separately from the two Markdown documents, push develop and verify CI. Earlier App.tsx and line-ending commits are not explicitly confirmed; inspect Git status/history rather than assume completion.
- Standing workflow: maintain both cumulative learning documents, commit at the end of each study day, and remind the learner at the next session if commits were forgotten.

---

## Day 4 continuation — 30 November–1 December 2026 (Brisbane time)

### 9. Dependency resolution and lifetimes
- Refactored TicketsController.cs and TicketService.cs for readable blocks, descriptive names and comments without intended behavioural changes. Preserved ITicketService contract. Reviewed primary constructors versus traditional constructors, inheritance versus interface implementation, and nested controller/service/DbContext resolution.
- Concrete-only registration works when the consumer requests the concrete type. Interface-only registration without an implementation cannot instantiate the interface. A mismatched constructor dependency fails at resolution. Multiple unkeyed registrations: single resolution uses the last registration; IEnumerable<T> resolves all matching unkeyed registrations in order. Keyed services select a specific implementation by key.
- Scoped lifetime is per registration and scope (normally a request), not per method call. Registering the same implementation separately under two service types can create separate scoped objects; a factory forwarding to the existing registration can share one instance. Transient creates an object per resolution; singleton is shared across scopes in one application container.
- Observed four separate requests with different TicketService GUIDs and DbContext context IDs; SQL logs showed SELECT with comments and ordering. Discussed same-scope reuse, mutable fields versus local variables, and independent transient state. Not every proposed lifetime experiment was confirmed executed.
- DbContext is scoped by default, tracks changes as a unit of work, and is not thread-safe. Avoid overlapping operations on the same context. Singleton-to-scoped captive dependency is unsafe; use a scope factory for appropriate background tasks. Development startup validation exercise deferred.
- Build constructs the provider and makes service registrations read-only; Run starts the host. Late service registration failure discussed, not experimentally confirmed.

### 10. Middleware and routing
- Temporary incoming/outgoing logging illustrated middleware wrapping downstream operations, including SQL execution. Short-circuit middleware returned HTTP 403 without reaching controller/service/database. Remove experiments before committing.
- Reviewed seven ticket endpoints and HTTP verbs, route parameters, query parameters, int route constraints and fallback routing. A missing numeric ticket ID returns controller 404; nonnumeric ID fails route matching and reaches API fallback 404. Unknown non-API paths reach SPA index fallback.
- Observed HTTP 400 validation problem for an invalid status query value. [ApiController] handles invalid model state automatically before action execution.

### 11. DTOs, model binding and validation
- Refactored TicketContracts.cs for grouped input/output records and readable annotations; learner confirmed build. DTOs define API contract without exposing EF navigation properties; input DTOs limit overposting. Positional records generate properties/constructor, value-based equality and shallow with-copy; nested mutable collections remain mutable.
- Reviewed Required, StringLength, EnumDataType and nullable Assignee. Frontend validation improves UX; backend contract validation enforces input rules; service validates database-dependent business rules.
- Direct PowerShell POST returned 400; curl quoting corrupted JSON and produced deserialization errors (input required and incomplete description), not verified field-level Required errors. Subsequent PowerShell attempts did not expose error body. Deferred reliable API response inspection to Postman/API testing. No claim that individual Title/Requester errors were observed.
- Closed tickets must reopen before transitioning to another working status. Valid enum input can conflict with current state; service throws InvalidOperationException and controller returns 409. Exception occurs before assignments and SaveChangesAsync, so no UPDATE is expected. Learner correctly explained this; actual 409 network capture not reported.

### 12. Service layer and SOLID
- Separation of concerns: controller handles HTTP, service orchestrates business rules and persistence, DbContext handles data access. Reviewed Single Responsibility, Open/Closed, Liskov Substitution, Interface Segregation and Dependency Inversion using project interfaces and hypothetical alternative implementations.
- Architecture quiz: title length affects request DTO and potentially entity/schema; closed-ticket deletion rule belongs in service; HTTP 201 belongs in controller; new resolution timestamp needs entity and migration, service assignment and possibly output DTO. Examples only; no feature/schema changes requested.

### 13. Async/await and cancellation
- Task and Task<T>, await and non-blocking I/O; async improves scalability rather than making SQL inherently faster. Task.Delay suspends the method without occupying a worker thread during the pending wait; Thread.Sleep blocks that thread but does not necessarily stop all requests. Corrected initial misconceptions and learner answered follow-up correctly.
- CancellationToken is unrelated to authentication. ASP.NET Core supplies request cancellation token, propagated through service and EF Core. Cancellation is cooperative; ignoring it can waste work. Cancellation does not guarantee undoing an already committed database transaction.
- Proposed delay and browser-disconnect tests; execution outputs not reported. Remove any temporary delay, logging and catch/rethrow experiment.

### 14. Exception handling — in progress
- Reviewed local catch translating business-rule exception into 409 and global UseExceptionHandler with AddProblemDetails for unexpected request exceptions. Automatic 400 validation differs from exception handling.
- Next exercise: temporary unexpected exception in ListAsync; predict build/start, 500 response, global middleware handling and application availability. Not yet confirmed executed. Remove temporary exception afterward.

### 15. Progress and revised roadmap
- Stage 1 complete. Stage 2: 15/17 topics complete, exception handling in progress, end-to-end breakpoint trace pending. Earlier eight-stage equal-weight estimate was 23.5% including partial Stage 2; this is not a mastery or time estimate. Expanded roadmap now has eleven stages (1 fully complete); no directly comparable percentage without redefining weights.

| Stage | Scope | Status |
|---|---|---|
| 1 | Setup, smoke tests, persistence, initial GitHub CI | Complete |
| 2 | ASP.NET Core fundamentals | 15/17 complete |
| 3 | EF Core, LINQ, SQL joins, relationships, migrations, tracking, transactions and indexes | Planned |
| 4 | React, TypeScript, hooks, forms, API integration | Planned |
| 5 | Redux Toolkit, thunks, selectors, async lifecycle | Planned |
| 6 | Debugging, logs, DevTools, Postman | Planned |
| 7 | Independent features, configurable sorting, testing | Planned |
| 8 | Azure foundations, App Service, Azure SQL, Azure DevOps CI/CD, secrets | Planned |
| 9 | Azure Functions and Logic Apps integrations | Planned |
| 10 | Entra ID, managed identities, RBAC, Azure Policy and governance | Planned |
| 11 | Azure Monitor, Application Insights, KQL and Bicep | Planned |

### 16. Azure trial and integration plan (agreed direction)
- Learner created an Azure free trial and wants hands-on pipelines, app hosting, secrets, Functions, Logic Apps, RBAC and policies. Reuse ServiceDesk rather than unrelated tutorials. Retain GitHub source repository; Azure Pipelines can build/deploy it. Existing GitHub Actions is CI only; do not claim deployments have occurred.
- Bring initial cloud deployment forward after Stage 2 and essential EF Core learning due to trial expiry. Check subscription credit, expiry, spending limit, regional availability and eligible free tiers before provisioning; budget alerts are not hard caps. Free allowances and dependencies can change; verify official pricing at execution. No Azure resources or pipeline grants confirmed yet.
- Proposed lab order: resource groups/tags/CLI/cost controls; App Service and Azure SQL; build/test/publish/deploy with Azure Pipelines YAML, agents, artifacts, approvals and rollback; Key Vault and managed identities; scheduled overdue-ticket Function; Logic App notification workflow; Entra app registrations, service principals, least privilege/RBAC, Policy, locks and audit; monitoring and Bicep.
- Use synthetic ticket data, protect deployed endpoints before public exposure, avoid committing credentials, prefer workload identity federation and managed identity where supported. Verify runtime support, pipeline grant and costs; self-hosted agent is a possible fallback. Clean up billable resources after labs. Architecture is proposed, not implemented.

### 17. Deferred questions and next session
- Park tangents until end of module/session: PowerShell HTTP error bodies, advanced DI factories and singleton validation lab, multithreading/task scheduling and async state machines, concurrency (Stage 3), advanced design patterns (Stage 7).
- Next: verify exception handling experiment, trace Create Ticket end-to-end with breakpoints, short Stage 2 assessment, then Stage 3. Check Azure trial expiry early.
- End-of-day: restore original scoped registration and single constructor dependency, remove all temporary experiments, retain readability refactors, build/smoke-test, inspect Git status and diffs, commit source and both cumulative logs separately, push develop, verify CI. Commit/push/build outcomes remain unconfirmed as of this entry. Remind learner next session if not confirmed.


---

## Continuation — 2 December 2026

### Stage 2 closure: exception handling and end-to-end debugging
- Tested an intentional exception in ListAsync. The collection endpoint returned HTTP 500 with generic ProblemDetails and trace ID, while the individual ticket endpoint remained available. Removing AddProblemDetails with parameterless UseExceptionHandler caused startup failure. Restored the normal configuration.
- Compared throwing middleware before and after the explicit exception handler in Development. The outer developer exception page exposed exception details for the former, whereas the configured handler returned generic ProblemDetails for the latter. Both returned HTTP 500. Do not expose diagnostic details in production.
- Traced Create Ticket through controller, input DTO, service, entity construction, Apply, Add, SaveChangesAsync and Map. Before Add the entity was detached, then Added with default CLR ID; after successful persistence the generated ID was populated and state was Unchanged. Observed cancellation while paused too long at a breakpoint. Another request committed its insert but the frontend timed out after 15 seconds. Tickets 11 and 12 were persisted despite client timeout, and ticket 13 returned successfully. A client timeout does not prove that a write failed. Retries can create duplicates; idempotency is deferred.
- Stage 2 coverage complete (17/17). DI lifetime reinforcement remains outstanding; do not confuse coverage with mastery. Scoped DbContext is reused within a request, not across requests. Multiple method calls on one service do not cause new constructor injection resolutions. Singleton must not hold a scoped DbContext.

## 3 December 2026 — EF Core and SQL

### Model configuration and relationships
- Reviewed actual ServiceDeskDbContext and Ticket.cs. Ticket.cs contains TicketStatus, Priority, Ticket and TicketComment; separate files are optional organisation, not a persistence requirement. DbSet represents a queryable entity set, not a loaded list. OnModelCreating configures a model that is normally cached.
- Conventions, data annotations and Fluent API establish mapping; explicit Fluent API normally takes precedence. Id is the primary key by convention, TicketId is the foreign key, and Comments and Ticket are collection/reference navigation properties. Non-nullable strings map to required columns with nullable reference types enabled; Assignee is optional. MaxLength configures storage length, whereas input DTO validation rejects invalid API input. NOT NULL does not prohibit empty strings.
- Status and Priority use string conversions with maximum length 20; SQL Server provider defaults to Unicode nvarchar. IsUnicode(false) would configure non-Unicode mapping. No mapping change was requested.
- Relationship configuration: HasOne(comment => comment.Ticket), WithMany(ticket => ticket.Comments), HasForeignKey(comment => comment.TicketId), OnDelete(DeleteBehavior.Cascade). Lambda parameter types change along the chain. Required FK is non-nullable; making it nullable can allow a comment with no parent if configured as optional. Removing a navigation does not necessarily remove the FK; adjust mapping accordingly. Current conventions would infer the required relationship and cascade behavior. Include retrieves related entities; relationship configuration alone does not load them.
- Compared relational separate tables to MongoDB embedded documents. Collection expression [] creates an empty list; null! suppresses a compiler warning without guaranteeing runtime non-nullness.
- Reviewed HasData model-managed data, fixed IDs/timestamps, migrations, and alternative initialisation approaches including UseSeeding/UseAsyncSeeding. Removing HasData can generate deletion operations; do not apply such a migration blindly. Separate IEntityTypeConfiguration classes are a possible future refactor. Migration and snapshot topic marked covered at learner's request based on prior experience, without repeating the lab.

### Indexes and safe database practice
- Reviewed clustered/nonclustered, composite, filtered, unique and covering indexes, read/write trade-offs, selectivity and query plans. Confirmed learner saw IX_Comments_TicketId. EF convention creates FK indexes; SQL Server does not automatically index every FK. Learner reported a status query used the ID index; precise execution-plan operator not verified. Small tables may favour scans; do not optimise without measurement.
- Safety incident: a proposed transaction rollback exercise against the actual database resulted in ticket 10 being deleted, and learner reported rollback had no corresponding BEGIN TRANSACTION. Exact cause and recovery are unconfirmed. Do not repeat destructive exercises against real project data. Use read-only metadata/query checks on existing data and isolated disposable test databases for writes, after verifying target and safeguards.

### LINQ, execution and tracking
- Where filters, Select projects, OrderByDescending sorts, Take limits, Skip offsets, Any checks existence and Count aggregates. Projection of Title produces List<string>, not List<Ticket>. Selecting only required fields can reduce transferred data.
- IQueryable supports provider translation; IEnumerable may still be deferred but its LINQ-to-Objects Where filters in application memory. List is materialised. Prefer translatable filtering and pagination in the database. Sorting alone does not reduce row count; sorting with Take does. Use a unique tie-breaker for deterministic pagination.
- Where returns a new query rather than modifying the original. Reassign when building conditional filters, or chain Where directly into ToListAsync. Learner correctly predicted that discarding the Where return value executes an unfiltered query. ToListAsync materialises results.
- AsNoTracking still executes SELECT; it avoids registering returned entities with the context tracker. Read methods use it; update/delete methods use tracked entities. Detached object property changes are not automatically persisted. Debugger screenshot showed greyed-out values (ID 11, Unchanged, count 1) without an active yellow execution indicator; likely stale values. Suggested fresh GET /api/tickets/11 at breakpoint; corrected Detached/count 0 result not explicitly confirmed. Topic covered, practical verification optional.

## 4 December 2026 — Query performance, transactions and Azure DevOps

### SQL and EF Core completion checkpoint
- Practised SELECT, IN with quoted string values, <> / !=, AND/OR precedence, ORDER BY DESC and TOP (5). AND binds more tightly than OR; use parentheses to express intended logic. Pagination illustrated with OFFSET/FETCH and Skip/Take; page 3 at five rows per page skips ten. No pagination feature implemented.
- Learner requested moving away from standalone SQL/LINQ drills and learning queries through actual features. SQL joins and aggregation (GROUP BY/HAVING) deferred to reporting and development.
- N+1 problem: one initial query plus a query per parent, e.g. querying comments in a ticket loop. Existing Include avoids this pattern with a default single query using LEFT JOIN. Projection can retrieve counts without full comment collections. Consider split queries for large related collections, inspect SQL logs, ToQueryString and execution plans. No optimisation applied.
- SaveChangesAsync normally commits its changes atomically with SQL Server. AddCommentAsync adds a comment and updates ticket UpdatedAt in one save. Separate saves may need an explicit transaction when both must succeed together. Transactions alone do not prevent lost updates. Learner correctly explained this. Current update DTO can overwrite stale values. Optimistic rowversion implementation must carry original version through client/API to detect stale edits; deferred. Pessimistic locking discussed conceptually.
- Proposed composite Status/UpdatedAt index for filtered recency queries; no index change made. Measure real workload before changing indexes. Stage 3: 13/15 covered (86.7%), two topics deferred. No claim of full mastery or full stage completion.

### Stage 8 brought forward: environment and organisation
- Azure Portal screenshot: A$301.36 promotional credit remaining, expires 24 December 2026 (20 days from 4 December). Subscription Active, Owner role, Azure Plan, current cost 0.00, no resources and 58 unused free service allowances. Spending limit not directly confirmed. Do not upgrade to pay-as-you-go or purchase Marketplace resources. Verify eligibility and pricing before provisioning; budget alerts are not hard caps.
- Reviewed Entra tenant, subscription, resource groups and resources. Proposed rg-servicedesk-dev for future labs; not created. Keep synthetic data and restrict application access before public deployment because current API has no authentication.
- Azure DevOps organisation created (ahmadsaif229). Private ServiceDesk project created as directed; learner reached organisation Parallel jobs settings. Screenshot confirmed private Microsoft-hosted free tier: one parallel job, 1,800 minutes/month, zero consumed. Self-hosted allowance: one parallel job, zero purchases. Hosted capacity is separate from promotional Azure credit. Prefer hosted agent initially.
- Next: connect existing private GitHub ServiceDesk repository via Azure Pipelines, restrict GitHub app permissions to this repository, author YAML and validate develop first. Retain GitHub Actions. No pipeline connection, YAML, Azure deployment or cloud database has yet been confirmed.

### Current roadmap and handover
| Stage | Status |
|---|---|
| 1 Setup and initial CI | Complete |
| 2 ASP.NET Core | Coverage complete; DI reinforcement deferred |
| 3 EF Core and SQL | 13/15 covered; joins and aggregation deferred |
| 4 React | Planned |
| 5 Redux | Planned |
| 6 Debugging | Planned; earlier exercises completed |
| 7 Independent features | Planned |
| 8 CI/CD and Azure deployment | In progress; environment and agent allowance checked |
| 9 Functions and Logic Apps | Planned |
| 10 IAM and governance | Planned |
| 11 Monitoring and IaC | Planned |

- End-of-session Git screenshot showed unstaged ServiceDesk.Api/Data/ServiceDeskDbContext.cs and ServiceDesk.Api/Program.cs. Learner describes changes as refactoring. Build, commit source separately from these two cumulative logs, push develop and check existing CI. Learner requested replacement logs and will perform commit/push locally; results pending. No merge to main yet.
- Next session: confirm push/CI, create Azure Pipeline from GitHub, review repository permission scope, write and explain YAML, validate build and publish artifacts, then provision resources with explicit cost/security checks. Keep explanations practical; park tangents and revisit deferred topics during feature development.

---

## 4 December 2026 — Continuation: CI, artifacts and cloud hosting

### Azure Pipelines and Git automation
- Learner confirmed refactor/documentation push readiness. Installed Azure Pipelines GitHub App with access limited to the private ServiceDesk repository. GitHub remains the source of truth.
- Created `azure-pipelines.yml` locally on develop after the portal's starter wizard offered to commit directly to main. Selected existing YAML in Azure DevOps. Trigger includes develop, `pr: none`, Ubuntu hosted agent, checkout, UseDotNet@2 with global.json, Node.js 24, NuGet restore, npm ci, TypeScript validation, frontend build and Release backend build.
- First manual run passed (46 seconds in run list); NodeTool@0 emitted deprecation warnings. Replaced with UseNode@1 and `inputs.version: '24.x'`. Automatic Individual CI run passed (47 seconds), commit 981a6565. This verified push-triggered CI independently of the manual run. GitHub Actions remains active.
- Added reusable `git-save.ps1` for selective staging, commit and push. Script checks develop, refuses pre-existing staged changes and invalid file paths, and stops on Git failures. Downloaded unsigned script initially blocked by PowerShell execution policy; learner unblocked the specific file and confirmed both CI workflows passed. Do not disable system-wide execution policy. Script does not pull, merge, reset or force-push; it does not run a local build.
- Local `dotnet publish ServiceDesk.Api/ServiceDesk.Api.csproj -c Release -o "$env:TEMP\ServiceDesk-Publish"` succeeded. Inspected DLLs, dependencies, runtimeconfig, web.config and wwwroot. Framework-dependent net10.0 output requires compatible .NET and ASP.NET Core runtimes. React assets were already built locally; JS bundle 317,910 bytes, Brotli 90,780 bytes. Publish alone does not necessarily rebuild React or include the database/User Secrets.
- Extended pipeline with `dotnet publish --configuration Release --no-build --output "$(Build.ArtifactStagingDirectory)/servicedesk"` for the API project and PublishPipelineArtifact@1. Run passed in 51 seconds, commit 1cdb7e36, one published artifact named servicedesk. Learner inspected contents in portal and confirmed expected files. Artifact publishing complete; no automated tests or CD yet.

### Azure infrastructure and quota troubleshooting
- Created rg-servicedesk-dev with Project=ServiceDesk, Environment=Development, Purpose=Learning, ManagedBy=Manual. Initially selected Austria East accidentally; recreated the empty group in Australia East. Resource group location stores management metadata and does not require contained resources to share the region. No unrelated group deletion intended.
- Attempted Linux App Service Plan asp-servicedesk-dev, F1, Australia East. ARM preflight validation failed with SubscriptionIsOverQuotaForSku: quota 0, usage 0, required 1. Quota screen showed zero across checked App Service tiers/regions; learner reported no region with F1 quota. Subscription ineligible for adjustment. Credit and quota are separate. Did not upgrade to pay-as-you-go or create a paid plan.
- Registered Microsoft.App resource provider; Container Apps environment quota then showed 0 of 1 in East Asia and other regions. Australian filters returned no entries. Selected East Asia for application resources while retaining Australia East resource group. Registration alone does not create resources.
- Provisioned cae-servicedesk-dev and ca-servicedesk-dev using Consumption profile, no dedicated profile, no zone redundancy, default managed networking, public network access, no private endpoint, and planned no persistent logs. Quickstart Hello World image used 0.25 vCPU / 0.5 GiB, HTTP ingress and target port 80. Deployment succeeded; browser confirmed Hello World.
- Scaling screen confirmed zero active replicas while idle; min 0, max 10, cooldown 300 seconds, polling 30 seconds and HTTP scaling rule. Recommended max 1 and retain min 0. Final scaling settings not verified. Revision-scoped configuration is immutable; changes produce a new revision. Scale-to-zero reduces idle compute use, not a hard spending cap.

## 5 December 2026 — Docker, Azure SQL and runtime identity

### Docker practical work
- Installed Docker Desktop for Windows using per-user WSL 2 approach. Existing PowerShell did not recognise docker; restarting terminal resolved command discovery. Docker engine running and `docker run --rm hello-world` succeeded after downloading image. Explained image vs container, registry, CLI/engine, tags, and --rm removing an exited container rather than its image. Additional stopped-container exercise not confirmed.
- Verified actual API csproj targets net10.0, React 19/Vite 7, Redux Toolkit, package.json build `tsc --noEmit && vite build`, Vite output `../ServiceDesk.Api/wwwroot`, dev proxy localhost:5080 and dev port 5173. CI's explicit TypeScript check duplicates npm run build's check; optimisation deferred.
- Created root Dockerfile with three stages: node:24 builds frontend; dotnet/sdk:10.0 restores and publishes API with freshly built wwwroot; dotnet/aspnet:10.0 runs published app as APP_UID with ASPNETCORE_HTTP_PORTS=8080, EXPOSE 8080 and ENTRYPOINT dotnet ServiceDesk.Api.dll. `.dockerignore` excludes .git, build outputs, node_modules, wwwroot, local secrets/env files and SQL backups. Appsettings.json retained with empty ServiceDesk connection string and AllowedHosts localhost. Image servicedesk:v1 built successfully. Commit/push of Docker files was instructed but not separately confirmed.
- Ran `docker run --name servicedesk-local -d -p 127.0.0.1:8080:8080 servicedesk:v1`. Logs confirmed Production, /app, listening 8080; frontend loaded but ticket query failed with uninitialised connection string. Expected because local User Secrets/Windows authentication are not available to the Linux container. Generic ProblemDetails frontend error confirmed exception-handling path. Local container stop instructed, not independently verified. Local SQL database intentionally not modified.

### Azure SQL and migration safety
- Created SQL logical server sql-servicedesk-dev and ServiceDeskDb in East Asia using Microsoft Entra-only authentication, configured learner as Entra admin, General Purpose serverless Gen5 max 2 vCores, 32 GB storage, locally redundant backups. Free offer screenshot confirmed estimated free, overage billing disabled and auto-pause when free limits reached. Keep monitoring allowance and trial expiry; ancillary services may cost extra.
- SQL firewall initially allowed current client IP only. Connected with SSMS Azure Active Directory Universal with MFA (older Entra terminology), explicit ServiceDeskDb, encryption and certificate validation. Read-only target checks confirmed by learner. No local database migration intended.
- Generated idempotent migration SQL via `dotnet ef migrations script --idempotent --project ServiceDesk.Api --startup-project ServiceDesk.Api --output "$env:TEMP\ServiceDesk-Migrations.sql"`. Reviewed actual InitialCreate migration 20261124130620: history table, Tickets/Comments, identity PKs, nullable Assignee, nvarchar enum columns, FK cascade, status and FK indexes, three synthetic seed tickets and history record version 10.0.0.
- Added Azure engine/server/database guard, SQLCMD `:ON ERROR EXIT`, SET XACT_ABORT ON and later open-transaction guard. Initial editing accidentally removed history-table creation; execution failed with invalid object name __EFMigrationsHistory, SQLCMD stopped. Restored complete original migration and guard in fresh verified Azure query session. Learner confirmed migration and three seed records successful. No claim that initial failed session transaction was independently inspected. Never execute a selected fragment that skips safety checks; use fresh verified target and reviewed full script.

### Passwordless access and network security
- Enabled system-assigned managed identity for ca-servicedesk-dev. Created contained SQL user `CREATE USER [ca-servicedesk-dev] FROM EXTERNAL PROVIDER` in Azure ServiceDeskDb. First attempt hit broken SSMS connection; reconnected and checked user existence before retry. Learner confirmed success. Granted SELECT/INSERT/UPDATE/DELETE on dbo.Tickets and SELECT/INSERT on dbo.Comments, no broad db_owner/datawriter roles. Learner confirmed permissions. SQL permissions are separate from Azure RBAC; managed identity is not end-user login.
- Azure CLI 2.87.0 installed; authenticated using az login, verified subscription, retrieved outboundIpAddresses via az containerapp show and ConvertFrom-Json. Count 161. Individual allowlisting deemed impractical because dynamic addresses and rule maintenance. Enabled SQL server Allow Azure services exception (broad access including other tenants' Azure resources; authentication still required). Retained client-specific rule. Production alternative: private networking or stable egress with cost review.
- Restricted Container App ingress to current client IPv4 /32 (deny other traffic), sample remained accessible. Set runtime environment variables ConnectionStrings__ServiceDesk (Azure SQL endpoint, Authentication=Active Directory Managed Identity, Encrypt=True, TrustServerCertificate=False, Connection Timeout=60), AllowedHosts (actual app hostname), ASPNETCORE_ENVIRONMENT=Production. No credentials in source. Learner initially pasted descriptions instead of values; supplied actual values and proceeded. Cloud read success on 7 December confirms effective runtime configuration. IP restriction is temporary protection, not user authentication.

## 7 December 2026 — ACR and successful manual cloud deployment

### Registry and RBAC
- Provisioned acrservicedeskdev in East Asia, Standard tier, TenantReuse domain label scope, RBAC Registry Permissions, public network access, Microsoft-managed encryption, admin account disabled. Subscription free-services screen showed Standard Registry Unit 0/31 days, not in use. Chose Standard over Basic to use eligible allowance. Free offer does not extend trial expiry or guarantee all ancillary usage is free.
- Discussed domain label scope as DNS takeover mitigation, hashed login server, registry/repository/tag, private images despite public network endpoint. Verified registry through az acr show. Explained az login, Entra tokens, control plane vs data plane, resource names/IDs are identifiers not credentials. Owner role is broad; keep tokens/secrets private.
- Assigned AcrPull to Container App system identity and AcrPush to learner's account at registry scope; user assignment may be redundant with existing Owner rights in this registry mode. Learner confirmed login succeeded using `az acr login --name acrservicedeskdev` with Docker Desktop running.
- Retrieved actual loginServer using az acr show; tagged servicedesk:v1 with registry-qualified name and pushed image. Portal image selection confirmed servicedesk:v1 available. Manual image build/push is separate from existing CI artifact pipeline.

### Deployment and troubleshooting
- Replaced Hello World with ACR servicedesk:v1, system-assigned identity authentication, recommended container name servicedesk-api. Kept runtime variables; no startup command override. Changed startup/liveness/readiness TCP probes from 80 to 8080 and ingress target port to 8080. TCP probes only check listening socket, not SQL health. New revision 0000003 shown running with 100% traffic and 2 replicas; desired scale 0–1 still needs verification.
- Browser initially returned `RBAC: access denied` (ingress restriction). Checked current public IP and updated ingress allowlist rather than disabling it. React then loaded, but Axios timed out after 15 seconds. SQL serverless cold start and connection timeout mismatch suspected, not confirmed by logs. Subsequent screenshot showed all three seed tickets and correct status counters (Open 1, InProgress 1, Resolved 1, Closed 0), demonstrating successful cloud read path using managed identity. No database password used.
- SSMS subsequently failed with SQL error 40615 due to changed client public IP. Updated existing SQL firewall rule via Azure CLI after checking rule name. Learner confirmed all good. App remained independently authorised through Azure services exception. Avoid retaining stale client IP rules. Planned helper script for updating both ingress and SQL firewall, not implemented.
- Smoke-test checklist: create synthetic ticket, edit, change status, add comment, refresh/persistence, verify in Azure SSMS, verify scale 0–1. Learner reported all good for now, but individual CRUD results and scaling not explicitly reported. Read path verified; write test details remain outstanding. No deletion exercise required.

### Current roadmap and next session
| Stage | Status |
|---|---|
| 1 Setup and initial CI | Complete |
| 2 ASP.NET Core | Coverage complete; DI reinforcement deferred |
| 3 EF Core and SQL | 13/15 covered; joins and aggregation deferred |
| 4 React | Planned |
| 5 Redux | Planned |
| 6 Debugging | Planned; practical incidents covered throughout |
| 7 Independent features | Planned |
| 8 CI/CD and Azure deployment | In progress; CI, artifacts, Docker and manual cloud deployment verified |
| 9 Azure Functions and Logic Apps | Planned |
| 10 IAM and governance | Practical foundations covered; full module pending |
| 11 Monitoring and IaC | Planned |

- Next: create scoped Azure DevOps service connection using workload identity federation, automate image build/push with immutable commit/build tags, deploy to Container Apps preserving identity, environment variables, ingress, probes and scale. Verify deployed revision and rollback. Do not grant pipeline subscription Owner or share runtime credentials. Confirm permissions and service connection eligibility before authoring CD.
- Deferred: EF Core transient retry and Axios timeout/cold-start UX; automated tests; health endpoints; IP update helper; end-user authentication; tighter SQL networking; scaling confirmation; private registry access; monitoring and cost governance. Trial credit originally A$301.36 expiring 24 December 2026; current balance/spending limit not verified. Check costs and cleanup before expiry.
- End-of-session: replace both cumulative logs, commit using git-save.ps1 on develop and verify both CI workflows. No automatic CD exists yet. Commit/push for this documentation update remains pending until learner confirms.

## 11 December 2026 — xUnit and ticket status regression tests

### A database-free unit test suite

- Added `ServiceDesk.UnitTests`, a `net10.0` xUnit project, to the existing solution with a reference to `ServiceDesk.Api`. The first `[Fact]` verified that the runner could resolve the `Ticket` type from the API assembly. `dotnet test --list-tests` verified discovery, and a separate test run verified execution. The smoke test needs only assembly metadata.
- Practised Arrange, Act, Assert. Arrange provides the inputs and expected result, Act runs the behaviour, and Assert checks the observed result. A `[Fact]` covers one scenario. A `[Theory]` runs the same method for each `[InlineData]` row, which lets each case carry its own expected value.

### Extracting a business rule

- Extracted the transition predicate into the pure static `TicketStatusRules.CanTransition` method. `ChangeStatusAsync` passes the current and requested statuses to it after the tracked lookup and before any write. The guard preserves the exception text and the accepted path still assigns the status, refreshes `UpdatedAt` in UTC, and saves with the request cancellation token. [Status rule](../ServiceDesk.Api/Services/TicketStatusRules.cs) · [Ticket service](../ServiceDesk.Api/Services/TicketService.cs)
- Practised Boolean negation and short-circuit evaluation. `!` reverses a Boolean result, `&&` stops at the first false operand, and `||` stops at the first true operand. The condition `current != TicketStatus.Closed || requested == TicketStatus.Open || requested == TicketStatus.Closed` accepts any non-closed starting status at the first operand. For a closed ticket, it checks whether the requested status is `Open` or `Closed`. The service negates the result to decide when to throw.
- Started with individual facts for rejecting `Closed` → `InProgress` and allowing `Closed` → `Open`. Replaced them with a 16-row theory that covers every ordered pair, including same-status requests. Each row supplies an explicit expected result and uses `Assert.Equal(expected, result)`. `Closed` → `InProgress` and `Closed` → `Resolved` are the only rejected pairs. The Release run passed all 16 cases and the original smoke test. [Transition tests](../ServiceDesk.UnitTests/TicketStatusRulesTests.cs)

## 12 December 2026 — Azure RBAC and MFA troubleshooting

- Investigated Azure access through two separate checks. MFA verifies the sign-in identity through an additional factor. Azure role-based access control (RBAC) determines what that identity can do at a resource scope. Establish the signed-in identity, then check role and scope for the specific operation.
- Resolution was deferred. The session made no role assignment, MFA, Azure resource, or deployment configuration changes. The cause of the access issue and a successful resolution remain unverified.

## 13 December 2026 — Integration test host and isolated LocalDB

### Stage 1 — In-process host and test dependency overrides

- Added the separate `net10.0` `ServiceDesk.IntegrationTests` project with `Microsoft.AspNetCore.Mvc.Testing`. `WebApplicationFactory<Program>` uses the real API entry point and retains the controllers, middleware, ticket service, and SQL Server EF Core provider. Its dependency injection override replaces the `ServiceDeskDbContext` registration and its options for the `IntegrationTest` host only. The startup review found no database connection, migration, or seeding call before those overrides. [Integration test factory](../ServiceDesk.IntegrationTests/ServiceDeskWebApplicationFactory.cs)
- Studied how `public partial class Program { }` exposes the same entry-point type generated from top-level statements. The factory's parameterless constructor chains to the constructor that validates the supplied test connection string. A `readonly` field retains that validated value for the lifetime of the factory. The EF Core interceptor throws before synchronous and asynchronous connection opens, allowing the host and its services to be inspected offline.

### Stage 2A — Validate the dedicated target offline

- Compared LocalDB, a separate SQL Server Express service, and a dedicated SQL Server container. A private named LocalDB instance uses the already installed Windows runtime and isolates test files from `SQLEXPRESS` and existing LocalDB instances. The named instance runs under its owning Windows account and requires no TCP listener. A dedicated container remains an option for a future Linux CI job.
- Replaced TCP validation with an explicit test-only connection string for `(localdb)\ServiceDeskTests`, `ServiceDeskTestDb`, and Windows integrated authentication. Missing and invalid settings fail before host creation. Rejection cases cover other instances, TCP and raw pipe targets, shared aliases, SQL credentials, attached files, and alternate targets. SqlClient discarded a blank `Password=` option during parsing, which exposed a gap in the first validation attempt. Checking the original setting count as well as the parsed values closed it.
- Verified the effective SQL Server provider, instance, database, and authentication with the connection closed. The offline suite grew from 12 to **23 passing cases**. The 17 unit tests still passed independently, and the Release build had zero warnings and errors. [Offline configuration tests](../ServiceDesk.IntegrationTests/FactoryConfigurationTests.cs)

### Stages 2B and 2C — Provision and verify the empty test database

- Confirmed SQL Server 2025 LocalDB `17.0.4025.3` was installed and `ServiceDeskTests` was absent. Created and started that private instance under the current non-elevated Windows user, then verified the reported version and running state. The operation targeted only the newly created instance.
- Connected with Windows integrated authentication to `master` on `(localdb)\ServiceDeskTests`. Verified the engine was LocalDB `17.0.4025.3`, matched `master.mdf` to the named instance's directory, and confirmed `ServiceDeskTestDb` was absent. Repeated the checks in the creation session before issuing `CREATE DATABASE`. Verified `ServiceDeskTestDb` was `ONLINE` with **0 user tables**.
- Generated the idempotent SQL script from the existing EF Core migration and reviewed the `__EFMigrationsHistory` guards, `Tickets` and `Comments` schema and indexes, and the three seed rows already defined by `20261124130620_InitialCreate`. The script remains unapplied and the database remains empty. [Initial migration](../ServiceDesk.Api/Migrations/20261124130620_InitialCreate.cs)

### Verified baseline and next session

The automated baseline is **40 passing tests**, comprising **17 unit tests** and **23 offline configuration tests**, with zero failures or skips. Database-backed API test execution is still pending.

Start the next session at **Stage 2D — Apply the reviewed idempotent migration script**. Wait for explicit approval, recheck the dedicated instance and database, and apply the script only to `(localdb)\ServiceDeskTests` / `ServiceDeskTestDb`. Verify the schema, seed rows, and migration history after execution. The offline connection interceptor remains in place. [Git workflow and troubleshooting](Git_Learning.md#21-testing-checkpoints-and-git-workflow--1113-december-2026)
