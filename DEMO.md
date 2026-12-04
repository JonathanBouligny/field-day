# Field Day demo

A ten-minute local walkthrough that shows every moving part: the React page, the API, auth, the
flag, the database, and the function. Setup is in the [README](README.md). Each step says what to
do and what you should see.

Before you start, five processes are running: Postgres (Docker), Azurite, the API (`dotnet run`),
the Functions host (`func start`), and Vite (`npm run dev`).

## 1. The list page

Open http://localhost:5173. The page shows "Loading" for a moment, then a table of field days with
Date and Status. If the LaunchDarkly flag `show-id-column` is on for the Test environment, there is
an Id column too. Flip it in the dashboard and the column appears without a reload: the client-side
SDK streams the new value.

What ran: `FieldDayList` mounted, its effect called `GET /api/fielddays`, Vite proxied to the API,
the controller asked `FieldDayService`, which missed the cache, ran EF Core, and cached the list for
30 seconds.

## 2. Create one

Click **New**, pick a date, leave status Draft, click **Create**. You land back on the list and the
new row is there.

What ran: `POST /api/fielddays` with a JSON body and the dev bearer token. `[Authorize]` passed,
`CreateAsync` did `Add` + `SaveChangesAsync`, the cache key was removed, the API returned 201 with
a `Location` header, and `navigate("/")` remounted the list, which refetched.

Try it without the token to see the wall: in `web\.env.local` blank `VITE_DEV_TOKEN`, restart Vite,
submit again. The form shows `Post /api/fielddays failed: 401`. Put the token back.

## 3. The flag gate, from the terminal

Set a token variable (the one `dotnet user-jwts create --name alice --role admin --claim teamId=team-a`
printed), then:

```powershell
$alice = "<alice token>"
Invoke-RestMethod http://localhost:5049/api/fielddays/status/Draft -Headers @{ Authorization = "Bearer $alice" }
```

You get the Draft rows: alice is admin, so rule 1 of `status-filter` serves true.

Now a user no rule matches:

```powershell
dotnet user-jwts create --name bob --claim teamId=team-z --project src\field_day.Api
$bob = "<bob token>"
Invoke-RestMethod http://localhost:5049/api/fielddays/status/Draft -Headers @{ Authorization = "Bearer $bob" }
```

404, and the body is a ProblemDetails object with a `traceId`. Bob is authenticated and authorized;
the feature is not on for him. Add `team-z` to rule 2 in the dashboard, run the same command again
within a few seconds, and it returns 200. No restart, no deploy.

No token at all:

```powershell
Invoke-RestMethod http://localhost:5049/api/fielddays/status/Draft
```

401 with `WWW-Authenticate: Bearer`. The action never ran.

## 4. The function

In the `func start` terminal the timer `DailyStatusReport` is listed on `0 0 9 * * *` (09:00 UTC
daily). Fire it now:

```powershell
Invoke-RestMethod -Method Post http://localhost:7071/admin/functions/DailyStatusReport -ContentType "application/json" -Body "{}"
```

The func terminal logs: the flag check, `Found N field days in Error`, the template version
(`v1` or `v2`, from the `status-report-template` flag), and the "email", which `LoggingEmailSender`
writes to the log instead of sending. Flip `status-report-template` to `v2` in the dashboard and
fire it again: the body changes shape.

To see the Error path with data, create a field day with status Error in the form first.

## 5. The tests and the pipeline

```powershell
dotnet test field-day.sln
cd web; npx vitest run
```

Ten .NET tests (seven controller, three function) and three Vitest tests. The controller tests
build the same two targeting rules in code with LaunchDarkly `TestData`, so the Theory proves the
admin, team and fallthrough cases without a network. Every push to `master` runs the same thing in
Azure Pipelines as two jobs, .NET and web, with test results on the run page.

## 6. Where the secrets are

Nowhere in the repo. The connection string, the LaunchDarkly SDK key, and the dev JWT signing key
are in .NET user secrets; the Functions copy is in the gitignored `local.settings.json`; the browser
token is in the gitignored `web\.env.local`. The only LaunchDarkly string that reaches the browser
is the client-side ID, which is public by design.
