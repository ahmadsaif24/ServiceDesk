# Git Learning

**Project:** Service Desk — .NET 10 and React  
**Learning period:** 24–30 November 2026  
**Purpose:** A cumulative practical reference for Git, GitHub and continuous integration.

## 1. Git fundamentals

Git is a distributed version control system. GitHub hosts remote Git repositories and provides collaboration and automation features. A local commit is not automatically uploaded to GitHub.

| Area | Purpose |
|---|---|
| Working directory | Files currently being edited |
| Staging area (index) | Snapshot selected for the next commit |
| Local repository | Committed history on the computer |
| Remote repository | Shared history hosted on GitHub |

Typical flow: working directory → `git add` → staging area → `git commit` → local repository → `git push` → remote repository.

## 2. Repository setup and configuration

Run commands from the solution root in PowerShell.

```powershell
git --version
git status
git init -b main
```

Only initialise a repository if one does not already exist. `main` is our stable branch.

```powershell
git config --local user.name "Your Name"
git config --local user.email "Your GitHub Email"
git config --local --list
```

Configuration scopes: system applies to the installation, global to the Windows user, local to the current repository. Local settings normally override global settings. Commit author identity is separate from GitHub authentication.

## 3. Ignoring generated and sensitive files

Our project excludes generated .NET binaries, intermediate files, installed npm dependencies, generated React output, Visual Studio settings and local secrets. Example `.gitignore`:

```gitignore
**/bin/
**/obj/
**/node_modules/
**/dist/
ServiceDesk.Api/wwwroot/
.vs/
*.user
*.suo
.env
.env.*
!.env.example
secrets.json
appsettings.Local.json
*.mdf
*.ldf
*.bak
*.log
```

Commit source files, `.csproj`, `global.json`, `package.json`, `package-lock.json`, EF migrations, non-sensitive configuration, documentation, setup scripts and workflow YAML. The UserSecretsId is an identifier, not a password. Actual .NET User Secrets reside outside the repository and must not be committed.

`**/` matches nested directories; `*` matches characters within a path segment; a trailing slash restricts a pattern to directories. Comments start with `#`.

```powershell
git check-ignore -v ServiceDesk.Api/bin/
```

`.gitignore` does not untrack already tracked files. `git rm --cached <file>` removes a file from the index while keeping the local copy. It does not erase previous history. If real credentials are committed, revoke or rotate them and assess history cleanup.

## 4. Staging, reviewing and committing

```powershell
git status
git add docs/ServiceDesk_Daily_Learning_Log.md
git diff --cached --stat
git diff --cached
git commit -m "docs: update daily learning log"
git log --oneline
```

`git add .` stages eligible changes under the current directory, including modifications, new files and deletions. Prefer staging specific files when documentation and experimental code changes coexist. `git diff` compares working files with the index; `git diff --cached` compares staged changes with the last commit. `--stat` summarises changed files. Press `q` to leave the Git pager.

### Practical incident: accidentally ran git add . (29 November)

The daily learning log was intended to be committed separately from experimental changes to `App.tsx`.

Before committing, safely unstage everything from the repository root:

```powershell
git restore --staged .
git status
git add docs/ServiceDesk_Daily_Learning_Log.md
git diff --cached --stat
```

This resets the staged snapshot to HEAD, preserving working files. To unstage just one file, use `git restore --staged <path>`.

**Warning:** `git restore .` without `--staged` can discard unstaged tracked-file changes. Do not confuse unstaging with undoing edits. If a commit or push already occurred, inspect history before choosing a recovery method; the staging fix alone will not undo it.

## 5. Remote repositories and authentication

Create a GitHub repository (we chose private), without adding a separate README, licence or gitignore when these already exist locally.

```powershell
git remote add origin https://github.com/YOUR_USERNAME/ServiceDesk.git
git remote -v
git push -u origin main
```

`origin` is a conventional remote alias. `-u` establishes upstream tracking, allowing later `git push` and `git pull` without specifying the branch in the usual configuration.

### Practical incident: Repository not found

The initial push failed because another GitHub account was cached in Credential Manager. A private repository can appear not to exist when the authenticated account lacks permission. First verify that the repository exists in the browser and that the remote URL is correct.

```powershell
git credential-manager --version
git config --get credential.helper
git credential-manager github list
git credential-manager github login
```

If Credential Manager is installed but not configured, `git credential-manager configure` can configure it. Sign in with the intended GitHub account. Multiple accounts can coexist; no need to delete the other account.

```powershell
git remote set-url origin https://YOUR_USERNAME@github.com/YOUR_USERNAME/ServiceDesk.git
git remote -v
git push -u origin main
```

The username before `@github.com` helps select the credential account for this remote. The username in the repository path identifies the owner. Neither is a password. Use repository-local author configuration when switching between work and personal repositories.

## 6. Branching and pull requests

Our chosen learning workflow uses `main` for stable code, `develop` for ongoing work, `feature/*` for individual features and `fix/*` for fixes. This is a project convention, not the only professional branching model.

```powershell
git branch
git switch -c develop
git push -u origin develop
# For a future feature, from develop:
git switch -c feature/ticket-sorting
```

`git branch` displays local branches; `git switch` changes the active branch; `-c` creates and switches to a new branch. HEAD identifies the currently checked-out branch or commit.

For a documentation update, stay on `develop`, stage the intended file, commit and push. Open a GitHub pull request with base `main` and compare `develop`. Review changed files, provide a title and description, verify CI checks and merge. The PR describes what changed, validation, impact and outstanding work. A documentation-only PR is a learning choice, not a universal requirement.

After merging on GitHub, synchronise:

```powershell
git switch main
git pull --ff-only origin main
git switch develop
git merge main
git push
git log --oneline --graph --all --decorate
```

`--ff-only` refuses to integrate divergent histories automatically; if it fails, inspect the divergence rather than forcing a change. Do not delete the long-lived develop branch after merging.

### Conventional commit examples

| Prefix | Meaning |
|---|---|
| feat: | New functionality |
| fix: | Bug fix |
| docs: | Documentation |
| refactor: | Code restructuring without intended behaviour changes |
| test: | Tests |
| ci: | Pipeline changes |
| build: | Build and dependency changes |
| chore: | General maintenance |

Keep documentation commits separate from temporary debugging experiments.

## 7. Local versus remote state

| Reference | Meaning |
|---|---|
| main | Local branch |
| origin/main | Locally stored last-known remote branch state |
| main on GitHub | Actual remote branch |

`git switch` and `git status` do not contact GitHub. They can report that a branch is up to date even if a PR was merged on GitHub moments earlier.

```powershell
git fetch origin
git status
git diff main origin/main
git pull --ff-only origin main
```

Fetch downloads remote history and updates remote-tracking references without integrating changes into the working branch. Pull fetches and integrates into the current branch (merge or rebase according to options/configuration). Always check the current branch first.

A fast-forward moves a branch pointer to a descendant commit without creating an additional merge commit. In our earlier PR exercise, local main advanced from `51191f6` to `20443c2`; develop subsequently advanced to the same merge commit. All four local/remote-tracking references were synchronised at that point.

## 8. GitHub Actions and CI

Continuous integration automatically validates changes in an independent runner. Git uploads commits; GitHub Actions responds to configured events. Our successful CI run validates compilation, not full application behaviour or deployment.

Our workflow resides at `.github/workflows/ci.yml`. It responds to pushes to `main`, `develop`, and `feature/**`, pull requests targeting `main` or `develop`, and manual `workflow_dispatch` runs.

Key YAML concepts:

| Keyword | Purpose |
|---|---|
| name | Workflow display name |
| on | Trigger events |
| permissions | Token permissions (contents: read for our build) |
| jobs | Groups of steps |
| runs-on | Runner environment (ubuntu-latest) |
| steps | Ordered actions or commands |
| uses | Reusable GitHub Action |
| with | Inputs for an action |
| run | Shell command |
| working-directory | Directory for a step |

Our pipeline checks out code, installs the SDK from `global.json`, sets up Node.js 24, restores NuGet dependencies, installs npm dependencies, validates TypeScript, builds React and builds .NET in Release configuration.

```text
dotnet restore ServiceDesk.sln
npm ci                          # in ServiceDesk.Client
npx --no-install tsc --noEmit   # in ServiceDesk.Client
npm run build                   # in ServiceDesk.Client
dotnet build ServiceDesk.sln --no-restore --configuration Release
```

`npm ci` requires a lock file, installs its recorded dependency tree and fails when it conflicts with package.json. `npm install` is suitable for local dependency updates and can change the lock file. Commit package-lock.json.

Restore resolves dependencies; build checks compilation; tests verify behaviour. Our CI does not run local database migrations, access Windows User Secrets or deploy the application. Those are separate concerns. Local setup.ps1 creates the development database; CI does not need that database to compile the code.

### Practical incident: CI ran without a new PR

After PR #1 was merged into main, we pulled main, switched to develop, merged main and pushed develop. The push updated the remote branch pointer to the existing merge commit, even though Git reported zero new objects uploaded. CI ran because the push event matched the workflow. The displayed title, `Merge pull request #1 ...`, was the existing commit message, not evidence of a second PR.

Inspect the event and branch in the Actions tab; filter with `event:push branch:develop`. Running CI on both branches can repeat validation of the same commit. This is a resource-versus-assurance trade-off.

## 9. Current progress and next steps

- [x] Git repository initialised and pushed to GitHub.
- [x] Credential Manager account conflict resolved.
- [x] GitHub Actions CI successfully executed.
- [x] Development branch and pull request workflow practised.
- [x] Fetch, pull, remote-tracking references and fast-forward merges understood.
- [x] Accidental staging recovery explained; verify staging before committing.
- [x] Initial separate Git learning reference committed and pushed to develop (learner confirmed; CI result for that specific push not reported).
- [ ] Future practice: feature branches, merge conflicts, automated tests, publishing, deployment and CI/CD secrets.

## 10. Quick reference before each commit

```powershell
git branch --show-current
git status
git diff
git add <specific-file>
git diff --cached --stat
git diff --cached
git commit -m "type: concise description"
git push
```

Key rule: inspect first, stage deliberately, commit related changes together, and verify CI after pushing. Never assume a clean build means tests passed or that the application has been deployed.


## 11. Line endings and repository normalisation — 30 November

Observed warning: `LF will be replaced by CRLF the next time Git touches it` for the daily Markdown log. This is a line-ending conversion warning, not a build failure.

- LF (`\n`) is typical on Linux/macOS; CRLF (`\r\n`) is traditional on Windows. Git can normalise text to LF in the index while checking out platform-specific line endings.
- `git config --show-origin --get core.autocrlf` identifies the effective setting and its source. `true` normally normalises on add and checks out CRLF; `input` normalises on add without CRLF checkout conversion; `false` disables automatic conversion from that setting, but attributes can still specify conversion.
- A committed `.gitattributes` defines a shared repository policy. Proposed project policy:

```gitattributes
* text=auto eol=lf
*.bat text eol=crlf
*.cmd text eol=crlf
```

The Windows script exceptions are a chosen convention, not a universal requirement. Existing files in a working tree may retain their prior endings until rewritten or checked out. Do not assume the policy has already been committed.

```powershell
git config --local core.autocrlf false
git add .gitattributes
git add --renormalize .
git diff --cached --stat
git diff --cached
git ls-files --eol
```

`--local` affects this repository only. `git add --renormalize .` reapplies clean processing to tracked files under the current directory and stages the resulting contents. It implies `--update`, so a new untracked `.gitattributes` must be staged separately. It may stage ordinary edits or deletions too; use a clean working tree where practical and review the index. Unlike a regular add, renormalisation deliberately reprocesses previously tracked content even if the file was not edited. It is usually a one-time action when changing conversion rules, not a daily command. If the index already uses LF, there may be no additional changes.

`git ls-files --eol` example: `i/lf w/crlf attr/text=auto eol=lf Program.cs`. `i/` describes the index, `w/` the working file and `attr/` the effective attributes. Renormalisation does not necessarily rewrite working files immediately. Actual configuration and commit status have not been confirmed.

## 12. End-of-day commit discipline

Keep source refactoring, repository policy and learning documentation distinct where practical. A refactor improves structure without intended behaviour changes; `docs:` records documentation; `chore:` fits repository maintenance. Multiple local commits can be uploaded with one push. Check the current branch, status and staged diff before each commit; do not blindly stage all files. Verify the CI run after pushing. Do not commit temporary diagnostic code or deliberately broken dependency registrations.

For the current session, the intended commits are `refactor: organise ASP.NET Core startup configuration` and `docs: update ASP.NET Core and Git learning notes`. Both documents should be maintained cumulatively and committed at the end of each study day. If forgotten, review pending commits at the next study session.

## 13. Session close — 30 November–1 December 2026

Source refactoring covered TicketsController.cs, TicketService.cs and TicketContracts.cs. Program.cs may already have been committed in a previous session; inspect status/history instead of assuming. Remove temporary DI registrations, GUID/counter logging, duplicate calls, middleware, delay and simulated exceptions before staging. Build and smoke-test locally. Keep documentation separate from source refactors.

```powershell
git branch --show-current
git status --short
git diff --stat
git diff --cached
# Stage only intended changed source paths, review, then commit.
git add ServiceDesk.Api/Controllers/TicketsController.cs ServiceDesk.Api/Services/TicketService.cs ServiceDesk.Api/Contracts/TicketContracts.cs
git diff --cached
git commit -m "refactor: improve ticket API code readability"
git add docs/ServiceDesk_Daily_Learning_Log.md docs/Git_Learning.md
git diff --cached --stat
git diff --cached
git commit -m "docs: record ASP.NET Core progress and Azure learning roadmap"
git push origin develop
git status
git log -2 --oneline
```

Include Program.cs only if it contains intended uncommitted refactoring. Do not create empty commits or mix unrelated staged changes. Check GitHub Actions for the develop push. Actual commit hashes, push and CI results have not yet been supplied.

## 14. Planned Azure DevOps extension

Keep GitHub as the source repository and use Azure Pipelines as an additional CI/CD learning environment. Compare GitHub Actions and Azure Pipelines triggers, agents/runners, YAML stages/jobs/steps, build artifacts, service connections, environments, approvals, deployment verification and rollback. Existing CI restores/builds/type-checks; automated tests and deployment remain future work.

Prefer workload identity federation for pipeline-to-Azure authentication and least-privilege service connections. Application secrets belong in secure configuration/Key Vault, not workflow YAML or repository history. Distinguish pipeline deployment identity from application runtime managed identity. Review branch triggers to avoid unnecessary duplicate builds. Check free hosted-agent grant or use a suitable self-hosted agent, verify subscription limits and costs, and protect public application endpoints. No Azure pipeline or deployment has been implemented yet.


## 15. Azure DevOps onboarding and CI/CD checkpoint — 4 December 2026

- Azure DevOps organisation ahmadsaif229 created, private ServiceDesk project setup proceeded. Parallel jobs screenshot confirmed Microsoft-hosted free tier for private projects: one parallel job, 1,800 minutes per month, zero used. Self-hosted: one parallel job, zero monthly purchases. No capacity purchase needed at this point. An agent executes pipeline steps; a parallel job limits concurrent execution. Additional jobs queue when the entitlement is occupied.
- Retain GitHub as the source of truth and GitHub Actions as existing CI. Azure Pipelines can consume the same private repository without moving source to Azure Repos. Azure DevOps organisation/project and Azure subscription/resource group are different concepts. Hosted pipeline entitlement is separate from Azure trial promotional credit.
- Next: Pipelines > Create Pipeline > GitHub. Restrict installation/authorisation to ServiceDesk where possible. Use develop for initial validation, keep YAML in source control, and explain triggers, agent image, restore, npm ci, type checking, build, publish and artifacts before deployment. No GitHub connection or pipeline run confirmed yet.
- Deployment prerequisites: verify subscription spending limit, runtime availability, resource costs, secure access, synthetic data, and least-privilege deployment identity. No Azure resource provisioned or app deployed. Trial screenshot showed A$301.36 credit expiring 24 December 2026.

## 16. Refactor and documentation commits — 4 December 2026

Learner's Git status screenshot showed two unstaged source files: ServiceDesk.Api/Data/ServiceDeskDbContext.cs and ServiceDesk.Api/Program.cs. Learner described them as refactoring. Keep the two source changes in one refactor commit and cumulative logs in a separate documentation commit. Learner requested no further diff walkthrough. Actual branch, build result, commit hashes, push and CI results have not been confirmed for this session.

Run from solution root, on develop, with no unrelated staged files and a successful build:

```powershell
git add ServiceDesk.Api/Data/ServiceDeskDbContext.cs ServiceDesk.Api/Program.cs
git commit -m "refactor: improve DbContext and startup readability"
git add docs/ServiceDesk_Daily_Learning_Log.md docs/Git_Learning.md
git commit -m "docs: record EF Core progress and Azure DevOps setup"
git push origin develop
```

Check GitHub Actions after pushing. Do not merge main yet. Keep daily learning documents cumulative and commit at the end of each study day. If not confirmed, revisit at the next session. Future Git learning will occur through practical Azure pipeline configuration rather than standalone syntax drills.

---

## 17. Azure Pipelines — 4 December 2026

- Connected existing private GitHub repository using Azure Pipelines GitHub App restricted to ServiceDesk. GitHub remains source of truth. Starter pipeline wizard offered commit to main; instead committed YAML locally to develop and selected Existing Azure Pipelines YAML file. `trigger` determines automatic execution, not where a file is committed.
- `trigger.branches.include: [develop]`, `pr: none`, `pool.vmImage: ubuntu-latest`, checkout self, UseDotNet@2 with useGlobalJson true, Node.js 24, restore, npm ci, TypeScript validation, frontend and Release backend builds. `@2` is task major version, not SDK version. Hosted agent is temporary and separate from laptop.
- Manual build succeeded, NodeTool@0 deprecated. Changed to UseNode@1 (`version`, not `versionSpec`). Automatic Individual CI run succeeded, 47 seconds, commit 981a6565. Both Azure and GitHub CI remain enabled. Build does not constitute automated behavioural testing or deployment.

```yaml
  - task: UseNode@1
    displayName: 'Install Node.js 24'
    inputs:
      version: '24.x'
```

### Reusable Git automation

Created root `git-save.ps1` and successfully committed it after resolving downloaded-script execution-policy restriction. Script uses PSScriptRoot, checks develop, rejects pre-existing staged changes and invalid/blank inputs, stages only existing specified files with literal pathspecs, displays status and staged summary, commits and pushes origin develop. Checks native exit codes; commit failure stops push, push failure retains local commit. Does not automatically pull, merge, reset, force-push, stage deleted files or run tests/build. Review changes when necessary even though repetitive commands are automated.

```powershell
Unblock-File -Path .\git-save.ps1
.\git-save.ps1 -Message "docs: update learning logs" -Files "docs/Git_Learning.md","docs/ServiceDesk_Daily_Learning_Log.md"
```

Unblock only a trusted reviewed downloaded script. No system-wide execution-policy change required. Both pipelines passed after script commit, per learner.

### Publish and artifacts

`dotnet build` compiles; `dotnet publish` prepares deployable output. Framework-dependent output includes app DLL, dependencies, runtimeconfig, static assets, not runtime itself or local SQL/User Secrets. Local publish checked in TEMP outside repository. React must be built first; npm run build already includes TypeScript validation.

Added Azure YAML steps:

```yaml
  - script: |
      dotnet publish ServiceDesk.Api/ServiceDesk.Api.csproj \
        --configuration Release \
        --no-build \
        --output "$(Build.ArtifactStagingDirectory)/servicedesk"
    displayName: 'Publish ServiceDesk application'
  - task: PublishPipelineArtifact@1
    displayName: 'Upload deployment artifact'
    inputs:
      targetPath: '$(Build.ArtifactStagingDirectory)/servicedesk'
      artifact: 'servicedesk'
      publishLocation: 'pipeline'
```

Automatic build passed in 51 seconds, commit 1cdb7e36, one artifact inspected successfully in portal. Artifacts persist outside temporary agents and can be passed between jobs/stages. Build once/deploy many principle: deploy same validated image or artifact rather than rebuild differently per environment. Current Docker image is built separately from CI artifact; future pipeline should make the actual deployed image traceable and validated.

## 18. Docker and cloud infrastructure — 5 December 2026

Docker Desktop installed; restarting PowerShell resolved PATH issue. Hello-world verified. Root Dockerfile uses Node 24 frontend build, .NET 10 SDK backend publish and ASP.NET Core 10 runtime stage, non-root APP_UID, port 8080. `.dockerignore` excludes unnecessary build outputs, local secrets and Git data; do not put credentials in image layers or repository. Vite actual output is API wwwroot. `docker build -t servicedesk:v1 .` succeeded; loopback-only local container loaded frontend but lacked database configuration (expected). Docker configuration commit instructed; exact commit not confirmed.

```powershell
docker build -t servicedesk:v1 .
docker run --name servicedesk-local -d -p 127.0.0.1:8080:8080 servicedesk:v1
docker logs servicedesk-local
docker stop servicedesk-local
```

Azure hosting design switched from App Service to Container Apps due to zero quota and ineligible quota increase. East Asia resources in Australia East resource group. Azure SQL schema deployed via reviewed idempotent migration script with target guard and SQLCMD stop-on-error. Runtime managed identity given only necessary SQL table permissions. See daily log for migration incident and network/security details. No pipeline database migration automation yet.

## 19. ACR and manual deployment — 7 December 2026

Standard ACR created in East Asia using eligible free registry-unit allowance, TenantReuse hostname scope, RBAC Registry Permissions and disabled admin account. Managed identity assigned AcrPull, developer account AcrPush. `az login` authenticates Azure CLI via Entra; resource names/IDs do not authorise access. Control plane ARM permissions differ from SQL data permissions and registry image operations.

Manual image publication sequence:

```powershell
az acr login --name acrservicedeskdev
$acrServer = az acr show --name acrservicedeskdev --query loginServer --output tsv
docker tag servicedesk:v1 "$acrServer/servicedesk:v1"
docker push "$acrServer/servicedesk:v1"
az acr repository show-tags --name acrservicedeskdev --repository servicedesk --output table
```

Tagging adds a reference, not a new build. Actual login server includes generated hash; retrieve it rather than hardcode an assumed hostname. Registry public network endpoint still requires authentication. ACR pull by app managed identity and passwordless SQL access verified through successful deployment. Container image and probes updated to port 8080. Revision 0000003 running, later app displayed three Azure SQL seed tickets. Ingress IP change caused RBAC access denied; corrected allowlist. Initial Axios timeout recovered on retry; root cause not established. SSMS error 40615 addressed by updating separate SQL firewall IP rule. See daily log. Runtime configuration, network access and deployment identity are distinct concerns.

## 20. Next: continuous deployment and service connections

- [x] GitHub and Azure Pipelines CI, manual and automatic runs.
- [x] Publish artifact and inspect output.
- [x] Git commit/push helper verified.
- [x] Docker image build, ACR push and manual Azure Container Apps deployment.
- [x] Cloud database read path via managed identity.
- [ ] Confirm full synthetic write smoke tests and desired scaling.
- [ ] Azure DevOps service connection with workload identity federation; separate deployment identity from app identity. Scope permissions to required registry and Container App operations. Do not use subscription Owner or shared admin credentials.
- [ ] Automated Docker build/push with unique commit/build tags, deploy same image, verify revision/traffic and rollback. Keep develop as learning branch; no main merge or production release assumed.
- [ ] Automated tests, deployment health checks, connection resiliency and IP update helper.
- [ ] Review duplicate CI validation, path filters for docs-only commits, artifact retention and cost controls after baseline CD works.

Trial expiry 24 December 2026; check current credits, free allowances and cleanup. Do not assume budget alerts cap spending. Preserve both cumulative logs, commit separately from application changes. Current documentation update has not yet been committed or pushed by learner.

## 21. Testing checkpoints and Git workflow — 11–13 December 2026

### 11 December — Review the test and source changes together

- Began on `develop` with `git status --short --branch --untracked-files=all` and preserved existing work. Review tracked files with `git diff`, and inspect new project and test files listed as untracked directly. Review `git diff --cached` before any authorised commit. Keep the solution entry, project references, production rule extraction, and its regression tests traceable in the diff.
- Adding the xUnit project with the CLI introduced extra platform mappings and rewrote the solution formatting. Reduced the diff to the project entry and its existing `Any CPU` Debug and Release mappings, preserving the repository's LF line endings. This made the solution change easier to review alongside the new `.csproj` and smoke test.
- Kept the initial assembly-resolution smoke test while moving the ticket rule to a pure method. The two `[Fact]` cases became a 16-row `[Theory]` with `[InlineData]` and explicit expected results. The Release run verified 17 tests. The daily log records the Arrange, Act, Assert pattern and the short-circuit behaviour tested by the matrix. [11 December daily entry](ServiceDesk_Daily_Learning_Log.md#11-december-2026--xunit-and-ticket-status-regression-tests)
- Investigated distinct verification failures. `NU1301` came from the sandbox being unable to resolve the NuGet feed, and the approved network-enabled retry restored packages. A cancelled compiler process reported `MSB5021`, then a single-worker Release build with build servers and shared compilation disabled passed. VSTest discovery timed out contacting its local test host in the sandbox. The approved retry returned a named test, and execution returned the expected pass count. Check actual discovery and execution output as well as the exit code.

### 12 December — Azure access troubleshooting checkpoint

- Investigated Azure RBAC and MFA. Confirm the identity and its sign-in requirements, then check the role assignment at the scope of the operation. Resolution was deferred, and no role assignments, MFA settings, or other Azure configuration changed. Keep this checkpoint separate from any later repository or deployment change.

### 13 December — Keep local database work separate from deployment

- Reviewed the integration project changes separately from the unit suite. The API entry-point change exposes `Program` to `WebApplicationFactory`, and the factory overrides the `DbContext` registration in the test host. Stage 2A tightened connection validation, kept the database-open interceptor, and raised the offline suite to 23 passing tests. The empty password case demonstrated why reviewing the raw settings and testing rejected inputs matters.
- Provisioned the private SQL Server 2025 LocalDB instance `ServiceDeskTests` and verified the dedicated `ServiceDeskTestDb` was online with zero user tables. Database provisioning was local to the Windows profile. The generated idempotent migration script was reviewed as a separate output and remains unapplied. Keep generated build outputs, local database files, and connection settings containing secrets out of Git. [13 December daily entry](ServiceDesk_Daily_Learning_Log.md#13-december-2026--integration-test-host-and-isolated-localdb)
- The verified baseline is **40 passing tests**, consisting of **17 unit tests and 23 offline configuration tests**, with zero failures or skips. Record the Release build and test output separately from any CI run or deployment. Pushing to `develop` can trigger automated Azure deployment, so a request to edit or review local files does not authorise a push. That includes running `git-save.ps1`, which commits and pushes.

Start the next session at **Stage 2D — Apply the reviewed idempotent migration script** after explicit approval. Verify the LocalDB target before execution and capture the resulting migration history and schema checks. This log update includes no commit, push, or deployment.
