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
