# Service Desk — Developer study guide

## 1. Architecture and request lifecycle

```
React component → Redux dispatch → async thunk → Axios HTTP request
 → ASP.NET middleware → controller → ITicketService / TicketService
 → EF Core DbContext → SQL Server
 ← DTO / JSON ← HTTP response ← fulfilled action ← Redux store ← UI renders
```

Start with creating a ticket. In `TicketForm.tsx`, a controlled form collects data. `App.tsx` dispatches `saveTicket`; the thunk calls `api.create`. The controller receives JSON and binds it to TicketInput. The service creates an entity and calls SaveChangesAsync. SQL Server generates the ID. The controller returns HTTP 201 and the ticket DTO. Redux updates its state and React rerenders. Follow this with breakpoints and the browser Network panel.

## 2. Backend foundations

### Dependency injection (DI)
DI supplies a class's dependencies from outside the class. The controller asks for `ITicketService` instead of constructing a service and database itself. In Program.cs, `AddScoped<ITicketService, TicketService>()` maps interface to implementation. ASP.NET resolves it for each request. This improves separation, substitution and testability.

```csharp
builder.Services.AddScoped<ITicketService, TicketService>();
public class TicketsController(ITicketService service) : ControllerBase { /* ... */ }
```

Transient = new instance each resolution. Scoped = one instance per request. Singleton = one instance for application lifetime. DbContext is scoped by default and not thread-safe; never capture it in a singleton. DI is a mechanism; dependency inversion is a design principle.

### Controllers, services and DTOs
Controllers handle HTTP concerns (route, body, response). Services contain operations and business rules (closed ticket must be reopened). Entities represent database data. DTOs represent the public API, avoiding circular navigation properties and accidental disclosure. Model binding converts JSON into TicketInput. `[ApiController]` automatically sends 400 for invalid model state. A missing ID returns 404, creation 201, successful deletion 204, conflict 409. OpenAPI describes the endpoints; it is not itself a graphical Swagger UI.

### REST and middleware
GET reads, POST creates, PUT replaces editable fields, PATCH changes status, DELETE removes. Idempotent means repeated identical requests have the same intended effect; POST creation is usually not idempotent. Middleware runs around requests. UseExceptionHandler catches unexpected errors and produces a standard problem response. UseStaticFiles serves the React bundle. The fallback serves the SPA for non-API client routes. Route matching directs requests to actions.

### Async/await and cancellation
Database IO is awaited without blocking a request thread. `Task<T>` represents future completion. CancellationToken flows from the request into EF operations so cancelled requests can stop work. Async does not automatically parallelise work; never run parallel operations on the same DbContext. Avoid `.Result` and `.Wait()` in asynchronous request code.

### EF Core and code-first migrations
EF maps C# entity classes to relational tables. DbSet represents a queryable entity collection. DbContext tracks changes and translates LINQ into SQL. A migration describes schema changes; applying it modifies the database. The first migration creates Tickets and Comments and seeds three rows. A foreign key links each comment to one ticket. Cascade delete removes dependent comments when a ticket is deleted. The primary key uniquely identifies a row; the status index can help status queries, but indexes cost storage and write performance.

```powershell
dotnet ef migrations add AddCategory
dotnet ef database update
```

Do not run these until making the category change in the exercises. Inspect the generated migration before applying. `AsNoTracking()` is useful for read-only queries; tracked entities are used for updates. `Include` loads related comments; without it the collection is not automatically loaded because lazy loading is not configured.

### LINQ and SQL
LINQ is Language Integrated Query. `Where` filters, `Select` projects, `OrderBy` sorts, `GroupBy` groups, `Any` checks existence. `IQueryable` builds an expression translated by EF; `ToListAsync` executes it. After materialising, LINQ runs in memory. Filtering before materialisation generally avoids unnecessary data transfer.

```csharp
var counts = await db.Tickets.GroupBy(t => t.Status)
    .Select(g => new { Status = g.Key, Count = g.Count() }).ToListAsync(ct);
```

Equivalent SQL practice (run in SSMS using ServiceDeskLearning):

```sql
SELECT Status, COUNT(*) AS TicketCount FROM Tickets GROUP BY Status;
SELECT t.Id, t.Title, c.Body FROM Tickets t
INNER JOIN Comments c ON c.TicketId = t.Id;
SELECT t.Id, t.Title, c.Body FROM Tickets t
LEFT JOIN Comments c ON c.TicketId = t.Id;
```

INNER JOIN returns matching rows only. LEFT JOIN also returns tickets without comments, with NULL comment fields. The EF relationship and Include express related-data loading without manually writing SQL. Parameters and EF LINQ protect ordinary values against SQL injection; avoid string-concatenated raw SQL.

### SOLID in this project
- Single responsibility: controller, service, and persistence have different reasons to change.
- Open/closed: another ITicketService implementation can be introduced without editing the controller.
- Liskov substitution: replacement implementations must preserve the service contract, including missing-ticket behaviour.
- Interface segregation: a future reporting consumer should not be forced to depend on unrelated mutation methods; split interfaces when real consumers warrant it.
- Dependency inversion: controller depends on an abstraction rather than a concrete EF service.
These are design goals, not proof that every SOLID principle is fully implemented.

## 3. React fundamentals

### Components, props and state
A component is a function returning UI. Props are inputs from a parent, and should not be mutated. State belongs to a component and changes via setters; React schedules a rerender. `TicketTable` receives tickets and onSelect via props. `TicketForm` keeps unsaved form data local. This prevents unfinished edits from modifying shared server data.

```tsx
const [search, setSearch] = useState('');
<input value={search} onChange={e => setSearch(e.target.value)} />
```

Controlled inputs derive their value from state. Use functional updates when the next value depends on the previous one. Spread makes a new object. List keys identify component instances; stable IDs are better than indexes for lists that reorder. `TicketForm` uses a key to reset local state when switching ticket/mode.

### useEffect
An effect synchronizes with something outside rendering: network requests, timers, subscriptions or DOM APIs. It runs after React commits a render. The dependency array specifies reactive inputs. `[]` means mount lifecycle (development StrictMode can rerun effects). No array means after each commit. Cleanup runs before a changed effect reruns and on unmount.

```tsx
useEffect(() => {
  const timer = window.setTimeout(() => setDebounced(value), delay);
  return () => window.clearTimeout(timer);
}, [value, delay]);
```

Do not use effects merely to compute a filtered array; derive it during render. Do not make the effect callback itself async (it should return cleanup or nothing). For production fetches, handle cancellation, stale responses and request deduplication. This app serialises normal user mutations using its busy flag; robust concurrent request handling is an extension.

### useMemo and useRef
`useMemo` caches a calculated value while dependencies stay unchanged. App uses it to derive visible tickets and totals. It is an optimisation, not a semantic guarantee. `useRef` stores a mutable value across renders without causing a rerender; TicketForm uses it to focus the first input. A custom hook (`useDebounce`) encapsulates reusable state/effect behaviour; each call has independent state.

### Context, prop drilling and useReducer
Prop drilling means passing data through intermediate components that do not need it. Context allows descendants to read a shared value directly. PreferencesProvider stores agent name and compact mode. `useContext` reads that value. Context consumers rerender when the provider value changes; avoid making one context for every unrelated state value.

`useReducer` groups related state changes into actions. A reducer receives previous state and action and returns next state. It must be pure, with no network calls or side effects.

```tsx
function reducer(state: Preferences, action: Action): Preferences {
  switch(action.type) {
    case 'agent': return {...state, agent: action.value};
    case 'toggleCompact': return {...state, compact: !state.compact};
  }
}
```

Use local state for one component, props for nearby communication, context for modest cross-tree preferences, Redux for shared application state with predictable update flows. Redux is not mandatory for every project.

### Redux Toolkit
`configureStore` creates the store. `createSlice` defines state, reducers and actions. A dispatch sends an action; reducers produce the next state. `useSelector` subscribes to selected state and `useDispatch` sends actions. Typed hooks prevent many TypeScript mistakes. Immer allows mutation-like syntax in slice reducers while maintaining immutable state.

`createAsyncThunk` manages pending, fulfilled and rejected actions for asynchronous operations. The thunk invokes Axios; the slice updates items, busy and error. `.unwrap()` returns the successful payload or throws on rejection, letting a form close only after success. Network calls must not occur inside reducers.

### TypeScript and Axios
TypeScript catches mismatched types at build time. The `Ticket` interface describes data, `Status` is a union of allowed strings. A type assertion (`as Status`) does not validate runtime input. Server-side validation remains essential. Axios wraps HTTP calls; a base URL avoids repeated paths. Relative URLs work through the Vite proxy and ASP.NET host. Inspect Network for request headers, body, HTTP status and response. TypeScript types do not guarantee the server returned the expected JSON.

## 4. Debugging and testing

Set a breakpoint in `TicketsController.Create`, `TicketService.CreateAsync`, and inspect entity values before and after SaveChangesAsync. Use F10 to step over, F11 to step into, F5 to resume. In browser DevTools, inspect Console, Network and Sources. Redux DevTools (optional browser extension) shows action/state history. In SSMS, check actual persisted rows.

Smoke test checklist:

| Test | Expected result |
|---|---|
| GET tickets after setup | HTTP 200 and three seeded tickets on fresh database |
| Create valid ticket | HTTP 201; new ID; visible in SQL |
| POST empty title using HTTP file | HTTP 400 |
| GET missing ID | HTTP 404 |
| Update ticket | HTTP 200 and new values persist |
| Add comment | Comment appears after reload |
| Closed → InProgress | HTTP 409; status unchanged |
| Delete ticket | HTTP 204; related comments removed |
| Search and status filter | Correct intersection of both filters |
| Stop API while Vite running, refresh | Error visible; restart and retry |

Unit tests isolate a rule or pure function; integration tests verify multiple components together (including database); end-to-end tests exercise browser workflows. This starter provides manual smoke tests, not an automated test suite.

## 5. Deployment and CI/CD
CI means automatically restoring dependencies, building and testing on changes. CD automates delivering or deploying a verified artifact. A CI workflow is included in `.github/workflows/ci.yml`. It builds the API and type-checks/builds React; it does not deploy or run database tests. GitHub runners are separate clean machines. Secrets belong in GitHub environment secrets or a secret manager, not committed YAML. The `dotnet publish` output can be hosted on IIS, Linux with a reverse proxy such as Nginx, or a cloud service. Configure production SQL connection and HTTPS separately. Apply reviewed migrations as a deployment step, not blindly on every instance startup. Before public deployment add identity, authorisation, secure configuration, logging, monitoring and automated tests.

## 6. Interview practice
Explain the complete flow of a POST request without reading the code. Explain why scoped lifetime is appropriate for DbContext, how EF determines INSERT vs UPDATE, when useEffect runs, why Redux thunk work is outside the reducer, and how you would troubleshoot a 500 response. Then implement an exercise without copying the solution. Distinguish what you implemented from the extensions you only studied.
