# ServiceDesk agentic development workflow

## Current state

| Area | Status |
| --- | --- |
| Local workspace | Codex Desktop works against the Windows checkout at `D:\ServiceDesk_NET10_React\ServiceDesk`. Repository inspection and the Git status check were verified on `develop`. |
| Project guidance | `AGENTS.md` and the `backend-testing` skill are present in the local checkout and were read during inspection. |
| Documentation research | The earlier ASP.NET Core 10 research used both Microsoft Learn MCP tools. The current search returned relevant results, and the fetch recheck returned a retrieval error. |
| Builds and deployment | Local build commands, GitHub Actions build validation and Azure deployment stages are documented or configured in the repository. |
| Automated testing | The solution contains the API project. The xUnit projects, test host, isolated database fixtures and CI test steps are proposed. No automated tests have been implemented or executed. |

## Local workspace and permissions

Codex Desktop reads and edits the local ServiceDesk checkout within the active chat's task scope and workspace permissions. The repository contains a .NET 10 ASP.NET Core API using EF Core and SQL Server, and a separate React and TypeScript client. Start with `git status --short --branch` to confirm the branch and identify existing edits. Use `develop` for current work, preserve the user's changes, and leave `main` untouched by direct edits. [Local development setup](../README.md)

The current managed workspace permits edits in approved roots and prompts for approval when a command needs access outside the sandbox. Project approval is a separate checkpoint. Before a substantial implementation, present the plan and observable acceptance criteria and wait for explicit approval. Migrations, destructive database operations, Azure resource changes, IAM changes, networking changes and deployment configuration changes also require explicit approval. `setup.ps1` applies a migration, so running it falls under that rule. [Repository instructions](../AGENTS.md)

## Repository instructions and reusable skills

The root `AGENTS.md` records the project architecture, Windows development setup, coding conventions, branch workflow, validation commands, testing rules, security limits and reporting expectations. It keeps HTTP binding and responses in controllers, business rules and EF Core access in services, and cancellation flowing from HTTP requests to the database. It also preserves the learning logs and calls for human review when the instructions need to evolve. [AGENTS.md](../AGENTS.md)

The repository's `backend-testing` skill provides a repeatable procedure for planning, writing and reviewing xUnit tests. It identifies the source files to inspect, helps choose between unit and integration coverage, and describes how to arrange synthetic data, assert persisted outcomes and report failures or gaps. Reusable skills make those decisions consistent across chats. Test infrastructure still needs its own approved implementation scope. [Backend-testing skill](../.agents/skills/backend-testing/SKILL.md)

## Microsoft Learn MCP

The earlier ASP.NET Core 10 research chat recorded calls to `microsoft_docs_search` for relevant articles and excerpts, followed by `microsoft_docs_fetch` for the ASP.NET Core integration-testing and EF Core testing-strategy pages. Search helps locate the applicable guidance. Fetch is intended to retrieve a specific article as Markdown for closer inspection. During this documentation pass, search returned results, the fetch recheck returned a retrieval error, and the articles were confirmed directly on Microsoft Learn. [ASP.NET Core 10 integration testing](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests?view=aspnetcore-10.0) · [EF Core testing strategy](https://learn.microsoft.com/en-us/ef/core/testing/choosing-a-testing-strategy)

The research informs the proposed test host. `WebApplicationFactory<Program>` can start the application on `TestServer`, create an `HttpClient` via `CreateClient()`, and override database configuration for the test run. ServiceDesk's persistence tests would exercise the real `TicketService` and EF Core SQL Server provider against a dedicated test database. [Customising WebApplicationFactory](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests?view=aspnetcore-10.0#customize-webapplicationfactory) · [EF Core testing strategy](https://learn.microsoft.com/en-us/ef/core/testing/choosing-a-testing-strategy)

## From requirements to review

```mermaid
flowchart TD
    A[Define requirements and scope] --> B[Inspect the checkout and relevant sources]
    B --> C[Break down work and define acceptance criteria]
    C --> D{Substantial change?}
    D -->|Yes| E[Human approves the plan]
    D -->|No| F[Implement within task scope]
    E --> F
    F --> G[Review the diff and run applicable checks]
    G --> H[Report evidence for human review]
    H --> I[Authorised Git actions]
    I -->|Push to develop| J[Azure pipeline builds and deploys]
```

1. **Specify the outcome.** Record the behaviour expected by users or callers, the constraints to preserve and what the task covers. Define acceptance criteria in observable terms such as an HTTP response, a saved value or a successful build.
2. **Inspect the repository.** Read nearby code, contracts, configuration, documentation and relevant CI definitions before deciding how to implement. Trace affected entry points through the controller, service and `DbContext`. Use Microsoft Learn for framework details and the repository for ServiceDesk behaviour.
3. **Decompose and implement.** Order work by dependency, for example test infrastructure, one regression scenario, then broader coverage. Identify approval checkpoints before implementation. Keep edits focused and preserve existing validation, cancellation and API contracts.
4. **Review and verify.** Inspect the diff for correctness, unintended changes, and adherence to the acceptance criteria. Run the affected builds and safe checks below. Report changed files, design decisions, commands and results, and any skipped or blocked checks. The human reviews the diff and evidence before deciding whether to commit or push.

### Build and test verification

| Check | Command or procedure |
| --- | --- |
| Backend Release build | From the repository root, run `dotnet restore ServiceDesk.sln` and then `dotnet build ServiceDesk.sln --no-restore --configuration Release`. |
| Frontend type check and build | From `ServiceDesk.Client`, run `npm ci` and then `npm run build`. The build runs the TypeScript check and Vite. |
| Manual smoke checks | Use the [study guide](STUDY-GUIDE.md#4-debugging-and-testing) and the [HTTP request examples](../ServiceDesk.Api/ServiceDesk.http) when relevant, with a verified local database target and synthetic data. |
| Automated tests (planned) | After the xUnit projects exist, run the affected project or filtered cases first, then any broader coverage the change warrants. Record the command and pass, fail and skip counts. Adding automated test execution to CI is a future change. |

The build and smoke procedures above are for implementation work. This documentation pass used repository inspection and documentation lookup.

## Security, test data and secrets

- Verify the database target before a database-backed check. Use a dedicated local SQL Server or LocalDB test database with synthetic tickets and fixtures isolated from one another. Keep the existing live Azure SQL database outside all test and smoke runs. Apply the approval rules to schema setup and destructive cleanup.
- Keep credential values outside source control, diffs, chat and command output. Use local .NET user secrets when SQL authentication is required and approved secret storage for CI or hosting. Refer to configuration keys by name without inspecting or exposing their values. [Local configuration guidance](../README.md)
- Preserve security controls and request validation during implementation and test diagnosis. The cancellation-aware Azure SQL cold-start retry belongs to the read-only ticket list. Keep writes outside that retry path. [Repository instructions](../AGENTS.md)

## Git and Azure CI/CD

Commits, pushes, merges and deployments require explicit human authorisation. GitHub Actions is configured to build the API and type-check and build the client on pushes to `main`, `develop` and `feature/**` branches, on pull requests targeting `main` or `develop`, and on manual dispatch. [GitHub Actions workflow](../.github/workflows/ci.yml)

**A push to `develop` triggers the Azure pipeline.** Its configuration runs build validation, builds and pushes the container image to Azure Container Registry, then deploys to Azure Container Apps when the preceding stages succeed on `develop`. The deployed app uses Azure SQL. Review the changes and their verification results before authorising a push with that deployment consequence. [Azure pipeline configuration](../azure-pipelines.yml)

## Practical example of proposed ticket status transition tests

**Requirement.** Preserve the existing status-change rule. A `Closed` ticket must reopen to `Open` before it can move to `InProgress` or `Resolved`. A request to set it to `Closed` again is allowed and refreshes `UpdatedAt`, as other accepted status requests do. [Ticket service](../ServiceDesk.Api/Services/TicketService.cs) · [Status endpoint](../ServiceDesk.Api/Controllers/TicketsController.cs)

**Proposed work.** After plan approval, set up .NET 10 xUnit unit and integration projects. Configure the HTTP test host with an explicit, dedicated SQL Server test target and fail setup before connecting if the target is missing or fails validation. Seed a synthetic `Closed` ticket with a known `UpdatedAt`. First capture the rejection through the existing `PATCH /api/tickets/{id}/status` route. Then extract the existing transition condition into a small pure method for a 16-case xUnit theory covering all pairs of the four defined statuses. Keep the tracked lookup, timestamp update and save in `TicketService`. [Proposed testing exercise](EXERCISES.md) · [Backend-testing skill](../.agents/skills/backend-testing/SKILL.md)

| Proposed case | Observable acceptance criterion |
| --- | --- |
| `Closed` → `InProgress` or `Resolved` | A PATCH with the requested string status returns HTTP `409 Conflict` with problem details. A fresh read shows the original `Closed` status and the original `UpdatedAt`. |
| Reopen and resume work | PATCH with `{"status":"Open"}` returns HTTP `200 OK` and persists `Open`. A subsequent PATCH to `InProgress` returns `200` and persists `InProgress`. |
| `Closed` → `Closed` | PATCH returns HTTP `200 OK`. A fresh read shows `Closed` and a refreshed `UpdatedAt`. Seed an older timestamp so the assertion is deterministic. |
| Full unit-test matrix | The 16 ordered pairs encode the existing policy. The two direct moves from `Closed` to `InProgress` or `Resolved` are rejected. The other 14 pairs are accepted. The theory runs without SQL Server. |

These are expected outcomes derived from source inspection and the earlier test plan. The xUnit projects, fixtures and assertions are pending implementation and execution.
