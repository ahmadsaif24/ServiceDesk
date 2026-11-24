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
