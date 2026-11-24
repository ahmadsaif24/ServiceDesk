# Service Desk | Local learning project

A full-stack IT support ticket management application for Visual Studio 2026, .NET 10, SQL Server 2022 and React 19 with TypeScript. No cloud account, external API keys or Docker required.

## 1. First-time setup (Windows)

1. Extract the entire ZIP into a writable folder, e.g. `C:\Projects\ServiceDesk`. Do not open the solution inside the ZIP.
2. Open SSMS and connect to your SQL Server 2022 instance with Windows Authentication. Copy the server name from the Connect dialog. In `ServiceDesk.Api/appsettings.json`, change `Server=localhost` to that server name if necessary. For a named instance, JSON needs two backslashes, e.g. `Server=localhost\\SQLEXPRESS;Database=ServiceDeskLearning;Trusted_Connection=True;TrustServerCertificate=True;`. If using LocalDB, use `Server=(localdb)\\MSSQLLocalDB`. The Windows account must have permission to create the new database. This creates a new learning database, not an existing production database. If using SQL authentication, use .NET user secrets rather than committing credentials: see troubleshooting below.
3. Open PowerShell in the extracted `ServiceDesk` folder (the folder containing `ServiceDesk.sln`). Verify `dotnet --list-sdks`, `dotnet ef --version`, `node --version`, `npm.cmd --version`.
4. Run:
   ```powershell
   powershell -NoProfile -ExecutionPolicy Bypass -File .\setup.ps1
   ```
   The execution-policy override applies only to this PowerShell process. The script restores NuGet packages, generates the first EF migration, creates/seeds the database, restores npm packages and builds the React frontend into `wwwroot`. Internet access is needed to restore packages. Read the script before running it.
5. Open `ServiceDesk.sln` in Visual Studio 2026. Set `ServiceDesk.Api` as startup project if needed, select its launch profile (not IIS Express), and press **Ctrl+F5** (or F5 to debug). Browse to **http://localhost:5080**. Three example tickets should appear.

The solution contains the ASP.NET Core project; the adjacent `ServiceDesk.Client` folder contains the editable React source. Open that folder in VS Code or Visual Studio's Open Folder view when working on the frontend. The setup script creates the frontend bundle so that launching the API in Visual Studio is sufficient for normal use.

## 2. Manual setup (equivalent to the script)

```powershell
dotnet restore .\ServiceDesk.sln
cd ServiceDesk.Api
dotnet ef migrations add InitialCreate  # first time only, skip if Migrations already exists
dotnet ef database update
cd ..\ServiceDesk.Client
npm.cmd install
npm.cmd run build
cd ..
```

If editing the frontend, use the development mode below or rebuild using `npm.cmd run build`. The production bundle does not automatically update when you edit TSX.

## 3. Frontend development with hot reload

Start the API in Visual Studio (port 5080). In a separate PowerShell:

```powershell
cd ServiceDesk.Client
npm.cmd run dev
```

Open http://localhost:5173. Vite forwards `/api` requests to the API on port 5080; no CORS policy is needed. This is the recommended mode for React exercises. Stop it with Ctrl+C. When finished, rebuild to update the version served by the API.

## 4. What to try first

- Create a VPN ticket with High priority and assign it to Alex.
- Select the ticket, change its status, add a comment and edit the title.
- Filter by status, search by requester, toggle compact mode and change the current agent.
- Refresh the browser; ticket changes persist in SQL Server.
- Close a ticket, then try changing it directly to InProgress. The server should reject it with HTTP 409. Reopen it first.
- Open `ServiceDesk.Api/ServiceDesk.http` in Visual Studio and send individual HTTP requests. Open http://localhost:5080/openapi/v1.json for the API definition in development mode.
- Read `docs/STUDY-GUIDE.md` and complete `docs/EXERCISES.md`.

## 5. Troubleshooting

| Problem | Action |
|---|---|
| SQL network error 26/40/53 | Confirm SQL service is running, use the exact server name that works in SSMS. |
| Login failed or CREATE DATABASE denied | Use an account authorised for the learning database. |
| Certificate trust error | Keep `TrustServerCertificate=True` for local development only. |
| Invalid object name Tickets | Run `dotnet ef database update` inside ServiceDesk.Api; check database name. |
| dotnet-ef not recognised | Install `dotnet tool install --global dotnet-ef --version "10.*"`, reopen terminal. |
| npm.ps1 cannot run | Use `npm.cmd` as shown above. |
| Blank UI / 404 at root | Run `npm.cmd install` and `npm.cmd run build` inside ServiceDesk.Client. |
| Port already in use | Stop the other process, or change the API launch port and Vite proxy together. |
| HTTP 500 | Check Visual Studio Output/Debug console for the underlying exception. |
| Restore fails | Check internet access, NuGet source nuget.org and npm registry settings. |

SQL authentication (optional): from ServiceDesk.Api run `dotnet user-secrets init` and `dotnet user-secrets set "ConnectionStrings:ServiceDesk" "Server=YOURSERVER;Database=ServiceDeskLearning;User Id=YOURUSER;Password=YOURPASSWORD;TrustServerCertificate=True;"`. Avoid storing passwords in source control. Run migration commands in Development environment if needed: `$env:ASPNETCORE_ENVIRONMENT='Development'`.

## 6. Scope and verification

This is a local educational app, not a production service desk. The current-agent field is a display preference, not authentication. Anyone who can reach the API can edit or delete tickets; do not expose this server publicly. Authentication, authorisation, auditing, concurrency, pagination and deployment are extension tasks. The supplied package versions are baseline versions; update compatible patch versions and commit the generated npm lockfile before team use.

The source and setup were prepared for the stated environment. The authoring environment does not have the .NET SDK or a SQL Server instance, so end-to-end execution has not been verified here. Run the smoke tests in the guide on your machine.
