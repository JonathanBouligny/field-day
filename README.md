# Field Day

A small event-management app built to learn and demonstrate a .NET and React stack end to end:
an ASP.NET Core Web API, EF Core on Postgres, an Azure Functions timer, LaunchDarkly feature flags,
xUnit with Moq, and a React front end with routing. A field day has a date and a status
(Draft, Published, Error). The API creates and lists them, a daily function reports the ones in
Error, and the React page lists and creates them.

This repo is a mirror of the Azure DevOps repo. CI runs in Azure Pipelines from
[`azure-pipelines.yml`](azure-pipelines.yml). The project is finished and archived in this state.
See [DEMO.md](DEMO.md) for a ten-minute walkthrough you can run locally.

## Stack

| Layer | Technology |
|---|---|
| API | ASP.NET Core on .NET 10, controllers, JWT bearer auth, RFC 9457 ProblemDetails |
| Data | EF Core 10 with Npgsql, code-first migrations, PostgreSQL 17 |
| Background | Azure Functions isolated worker, timer trigger, Azurite for local storage |
| Flags | LaunchDarkly server SDK in the API and Functions, client-side React SDK in the browser |
| Tests | xUnit, Moq, LaunchDarkly `TestData`; Vitest and Testing Library for React |
| Front end | React 19, TypeScript, Vite, react-router |
| CI | Azure Pipelines, two jobs: .NET build and test, React lint, build and test |

## Layout

```
src/
  field_day.ApplicationCore/   entities, enums and interfaces; references nothing
  field_day.Infrastructure/    Data/FieldDayContext, migrations, service implementations
  field_day.Api/               Web API host: Program.cs is the composition root
  field_day.Functions/         Azure Functions host: DailyStatusReport timer
tests/
  field_day.Api.Tests/         controller tests with Moq and a real LdClient over TestData
  field_day.Functions.Tests/   function tests with in-memory configuration
web/                           React app (list page, create form, mount/unmount entry points)
azure-pipelines.yml            CI definition
DEMO.md                        local demo script
```

Dependencies point inward: `Api` and `Functions` reference `Infrastructure`, which references
`ApplicationCore`. Controllers depend on interfaces, so the tests hand them Moq doubles and never
touch Postgres.

## Run it locally

Prerequisites: .NET 10 SDK, Node 22, Docker, Azure Functions Core Tools v4, Azurite
(`npm i -g azurite azure-functions-core-tools@4`).

1. Postgres:

   ```powershell
   docker run -d --name field-day-db -e POSTGRES_PASSWORD=dev -e POSTGRES_DB=field-day -p 5432:5432 postgres:17
   ```

2. API secrets (never committed; user secrets live outside the repo):

   ```powershell
   cd src\field_day.Api
   dotnet user-secrets set "ConnectionStrings:FieldDay" "Host=localhost;Database=field-day;Username=postgres;Password=dev"
   dotnet user-jwts create --name alice --role admin --claim teamId=team-a
   ```

   Copy the token the last command prints. Optionally add `LaunchDarkly:SdkKey` the same way;
   without it the API reads flags from `flags.json`.

3. Database schema:

   ```powershell
   dotnet ef database update --project src\field_day.Infrastructure --startup-project src\field_day.Api
   ```

4. Run the API (`dotnet run` in `src\field_day.Api`, listens on 5049 and 7287), then the front end:

   ```powershell
   cd web
   npm ci
   npm run dev
   ```

   `web\.env.local` (gitignored) holds `VITE_DEV_TOKEN=<the token>` and, optionally,
   `VITE_LD_CLIENT_SIDE_ID=<LaunchDarkly client-side ID>`. The dev server proxies `/api` to 5049.

5. The function, in two more terminals: `azurite --silent` and then `func start` in
   `src\field_day.Functions`. `local.settings.json` (gitignored) needs `AzureWebJobsStorage`
   set to `UseDevelopmentStorage=true` and a `ReportRecipient`.

## Tests

```powershell
dotnet test field-day.sln
cd web; npx vitest run
```

Ten .NET tests (seven controller, three function) and three Vitest tests, all green in CI.

## Design notes

- **Thin controllers, scoped service, scoped DbContext.** One `FieldDayContext` per request, disposed
  with the request scope. The LaunchDarkly client and `IMemoryCache` are singletons.
- **Authentication, then authorization, then feature flagging.** The JWT handler builds the
  principal, `[Authorize]` decides entry, and the `status-filter` flag decides what the caller sees.
  The flag's targeting rules (admin, allowed teams, fallthrough) live in the LaunchDarkly dashboard;
  the code builds an evaluation context from the claims and asks `BoolVariation` once.
- **Two flag patterns.** A boolean gate in the API, and a string flag in the function that selects
  the report template version (`v1` or `v2`) while the content lives in files.
- **Tests use the real evaluation engine.** `FakeLdClient` builds the same rules in code with
  `TestData`, so the Theory proves the admin, team and fallthrough cases without a network.
- **Two CI jobs** so a React lint failure cannot hide a .NET test failure. Test results publish
  with `succeededOrFailed()` so a red run still shows which test failed.
