# Practical debugging labs

Start with a working application. Use one experiment at a time, then revert it. The application ships with the correct code active, so your first run is not intentionally broken. The commented alternatives below can be copied into the named file. Record the symptom, root cause and fix before reading the explanation.

## B1 — LINQ query composition
File: `ServiceDesk.Api/Services/TicketService.cs`, ListAsync.

Replace the search assignment with the broken statement:
```csharp
// query = query.Where(t => t.Title.Contains(search) || t.Requester.Contains(search));
query.Where(t => t.Title.Contains(search) || t.Requester.Contains(search));
```
Run `GET /api/tickets?search=CRM` in ServiceDesk.http. Why are unrelated results returned? Restore the commented assignment. Explanation: Where returns a new IQueryable; it does not change the original. Note that the UI uses client filtering, so use the HTTP request to test server filtering.

## B2 — EF change tracking
File: TicketService.cs, FindTracked. Add `.AsNoTracking()` before Include. Change the status of an existing open ticket. Reload the browser. Why did the response show a changed status but the database did not? Remove AsNoTracking. EF only detects modifications to tracked entities unless explicitly attached/updated.

## B3 — Dependency injection
File: Program.cs. Comment out `builder.Services.AddScoped<ITicketService, TicketService>();`. Run GET /api/tickets. Read the server exception. Uncomment it. Explain why the controller cannot be activated and why manually constructing DbContext is not the appropriate repair.

## B4 — Model binding and validation
In ServiceDesk.http, send a POST with an empty title and then with an invalid priority string. Inspect HTTP 400. Temporarily remove `[Required]` from Title and test an empty title (not missing/null). Restore it. Explain why client-side required attributes are not enough.

## F1 — useEffect dependencies
File: `ServiceDesk.Client/src/hooks/useDebounce.ts`. Replace `[value,delay]` with `[]`. Type a search term. The debounced search remains at its original value. Restore the dependency array. Explain closures and why reactive inputs must be dependencies.

## F2 — Effect cleanup
Same file. Comment out `return ()=>window.clearTimeout(timer);`. Type rapidly, then clear the input. Observe delayed intermediate updates; place a breakpoint or log in the timeout to see all callbacks. Restore cleanup. Explain why cancelling old work matters.

## F3 — Immutable state
File: TicketForm.tsx, set function. Replace its body with:
```tsx
// setForm(old=>({...old,[key]:value}));
form[key]=value;
setForm(form);
```
Try typing. React may skip rendering because the object identity is unchanged. Restore the functional immutable update. Explain why mutation-like syntax inside an Immer reducer is different from mutating local React state directly.

## F4 — Prop drilling vs context
File: TicketTable.tsx. Remove `usePreferences` and receive `compact:boolean` as a prop. Pass `state.compact` from App. Then introduce a QueuePanel component between App and TicketTable which simply forwards compact. Observe the intermediate dependency. Restore context or keep the prop version and justify which is simpler for this small tree.

## F5 — Redux async failure
File: App.tsx, save function. Remove `.unwrap()` from the dispatch and replace the rest of the function temporarily with `await dispatch(saveTicket({input})); setMode('detail');`. Stop the API in Vite mode and attempt to save a new ticket. The form closes despite failure. Restore the original function. Explain the difference between a rejected thunk action and a rejected promise returned by unwrap.

## F6 — useMemo dependencies
File: App.tsx, visible useMemo. Remove `filter` from dependencies. Change only the status filter. Why may visible tickets remain stale? Restore it. Compare with a direct calculation without useMemo; both should be correct when dependencies are right.

## Extension challenges (no complete solution supplied)

1. Add Category to the Ticket entity, input/response DTOs, service mapping, TypeScript types and form. Generate a migration, inspect it and apply it. Add a category filter. Validate the full request lifecycle.
2. Add a `/api/tickets/stats` endpoint using server-side LINQ GroupBy and compare counts with SQL. Explain why calculating on the server scales better with paginated data.
3. Add pagination and priority sorting to ListAsync. Apply Where and OrderBy before Skip/Take. Return total count and current page. Update UI.
4. Add automated tests for status transition rules by extracting a pure policy function. Add integration tests against an isolated test database, not your main database.
5. Add authentication and roles (agent vs requester) using ASP.NET Core Identity or an external identity provider. Enforce access on the API, not just by hiding buttons. Replace the display-only agent name with an authenticated identity.
6. Add Dockerfiles and a local development compose configuration with SQL Server (requires Docker Desktop). Keep secrets outside committed files. Add automated tests to CI and plan a deployment with HTTPS.

For each challenge: write acceptance criteria, create a Git branch, implement in small commits, test both success and failure cases, and explain one trade-off in your own words.
