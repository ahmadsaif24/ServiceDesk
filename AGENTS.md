# ServiceDesk engineering instructions

## Project context

- `ServiceDesk.sln` contains `ServiceDesk.Api`, a .NET 10 ASP.NET Core REST API with EF Core 10 and SQL Server. The API is organized into `Controllers`, `Services`, `Contracts`, `Models`, `Data`, and `Migrations`.
- `ServiceDesk.Client` is a separate npm project using React 19, strict TypeScript, Vite, Redux Toolkit, and Axios. Its `src` directory contains components, ticket state, the API client, shared types, hooks, and preferences context.
- Follow `README.md`, `global.json`, and `ServiceDesk.Api/Properties/launchSettings.json` for Windows development. Use local SQL Server 2022 or LocalDB. Start the API with its project launch profile on port 5080 and run `npm run dev` from `ServiceDesk.Client` for Vite on port 5173. Vite proxies `/api` to the API. A frontend build writes to `ServiceDesk.Api/wwwroot`, which ASP.NET Core serves.
- GitHub Actions validates `main` and `develop`. `azure-pipelines.yml` builds and pushes the image to Azure Container Registry and deploys it to Azure Container Apps, where the app uses Azure SQL. **Pushing to `develop` triggers automated Azure deployment.**

## Development conventions

- Keep controllers thin. Handle HTTP binding and responses in controllers and keep business logic and EF Core access in services. Preserve scoped dependency injection and the existing controller → service → `DbContext` flow.
- Follow nearby code conventions, including C# record DTOs and data annotations, typed React function components and hooks, Redux Toolkit for ticket state, and React Context for preferences. Keep TypeScript strict and preserve the API contract, including string enums.
- Preserve input validation, async cancellation from HTTP requests through EF Core calls, and existing business rules. A closed ticket must return to `Open` before moving to another status.
- Keep changes focused. Avoid unnecessary dependencies and unrelated refactoring.

## Development workflow

- Before modifying files, check the current Git branch and working tree with `git status --short --branch`. Use `develop` for the current development workflow. Never modify `main` directly or overwrite existing user changes.
- Inspect the relevant source, configuration, and documentation before implementing. For substantial changes, present an implementation plan and observable acceptance criteria, then wait for explicit user approval before proceeding.
- Build and test affected components. From the repository root, run `dotnet restore ServiceDesk.sln` and `dotnet build ServiceDesk.sln --no-restore --configuration Release` for backend validation. From `ServiceDesk.Client`, run `npm ci` and `npm run build` for frontend validation. The frontend build runs the strict type check and Vite build.
- Report modified files, validation commands and results, assumptions, and remaining limitations. State which checks were skipped and why. Never claim that a build, test, or deployment succeeded unless it was actually executed and its result verified.
- Keep `AGENTS.md` consistent with the repository as architecture, tooling, and testing infrastructure evolve. Propose instruction updates for human review.

## Testing requirements

- The repository currently has no automated test suite. Use the manual smoke checks in `docs/STUDY-GUIDE.md` and requests in `ServiceDesk.Api/ServiceDesk.http` when relevant and safe.
- Once test infrastructure is established, add appropriate automated tests for new functionality and run the affected suite.
- Use isolated test databases and synthetic data for database-backed checks. Never run tests or smoke checks against the existing live Azure SQL database.

## Security and operational boundaries

- Do not weaken security controls, bypass failing tests, or remove existing validation simply to make an implementation pass.
- Never read, expose, or commit credentials or secrets.
- Obtain explicit approval before executing migrations or destructive database operations. `setup.ps1` applies a migration and requires that approval before it is run.
- Obtain explicit approval before changing Azure resources, IAM permissions, networking, or deployment configuration.
- Preserve the existing cancellation-aware Azure SQL cold-start retry for the read-only ticket list unless a change is specifically requested. Keep writes outside that retry path.
- Never commit, push, merge, or deploy without explicit user authorisation.

## Learning requirements

- Explain significant implementation decisions in plain language. Distinguish verified results from assumptions.
- Preserve the existing learning logs in `docs/ServiceDesk_Daily_Learning_Log.md` and `docs/Git_Learning.md`.
