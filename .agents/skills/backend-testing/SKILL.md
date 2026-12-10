---
name: backend-testing
description: Plan, write, or review xUnit unit and integration tests for the ServiceDesk ASP.NET Core API, ticket rules, and EF Core persistence.
---

# ServiceDesk backend testing

ServiceDesk currently has no automated test project or suite. Follow `AGENTS.md` and confirm the current infrastructure before running anything. If the suite is still absent, report that automated tests could not run. Add test infrastructure only when it is within the approved scope.

## Identify the behaviour

- Read `ServiceDesk.Api/Services/TicketService.cs` for business rules, `ServiceDesk.Api/Contracts/TicketContracts.cs` for validation, and `ServiceDesk.Api/Controllers/TicketsController.cs` for HTTP outcomes. Check `ServiceDesk.Api/Program.cs` and `ServiceDesk.Api/Data/ServiceDeskDbContext.cs` when testing binding, JSON, or persistence.
- Write the expected result and observable side effects before writing assertions. Cover success, invalid inputs, boundary values, and expected exceptions or cancellation where relevant. For example, reopening a closed ticket to `Open` succeeds, while changing it directly to `InProgress` produces HTTP 409 and leaves the persisted status unchanged.

## Choose and write tests

- Use unit tests for logic that runs without EF Core or ASP.NET Core. For controller results, substitute `ITicketService` and assert the response mapping. A direct controller call bypasses model binding and automatic validation.
- Use integration tests for HTTP validation and serialization, dependency injection, and persisted behaviour. Since `TicketService` uses `ServiceDeskDbContext` directly, use an isolated SQL Server test database for SQL Server query, constraint, or relationship behaviour. Use the application test host to exercise HTTP contracts.
- Use xUnit `[Fact]` for a single scenario and `[Theory]` for related cases such as a 120-character title and a 121-character title. Name tests for the operation, condition, and expected outcome, such as `ChangeStatus_ClosedToInProgress_ReturnsConflict`.
- Follow Arrange, Act, Assert. Arrange synthetic tickets and controlled dependencies, invoke one operation, then assert the specific outcome and any relevant persisted state. Use `Assert.ThrowsAsync<TException>` for an expected async exception where the exception is the contract. Verify rejected writes leave existing data intact where relevant.
- Substitute external dependencies in unit tests. Give database-backed tests independent synthetic data and isolate fixtures so tests can run in any order. Verify the target is a dedicated test database before any database-backed run. Never use the existing live Azure SQL database or real customer data. Follow `AGENTS.md` for approvals before migrations or destructive operations.

## Run, investigate, and report

- Once infrastructure exists, locate the actual test project and its documented runner. Run the affected tests first and broader backend coverage when the change warrants it. Report the commands executed, pass/fail/skip counts, and checks that were blocked or unrun.
- Reproduce failures with the smallest relevant test. Compare the expected rule with the failure output, fixture setup, and environment to determine whether the application, test, or environment needs correction. Keep assertions, application validation, and security controls intact while investigating. Re-run the failing case and related tests after a fix.
- Report remaining coverage gaps by behaviour and test level, with the reason each case remains unverified. Distinguish executed results from proposed or manual checks.
