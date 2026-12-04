# Field Day web

React 19 + TypeScript + Vite front end for the Field Day API. See the [root README](../README.md)
for setup and the full stack.

- `src/mount.tsx` exports `mount(element)` and `unmount()`, so a container app can mount this into
  a drawer (the micro frontend shape). `src/main.tsx` is the standalone entry that calls `mount`.
- `src/App.tsx` has two routes: `/` lists field days, `/new` creates one.
- `src/FieldDayList.tsx` fetches once on mount with the `ignore` cleanup, and shows an Id column
  when the LaunchDarkly client-side flag `show-id-column` is on.
- `src/api.ts` is the only place that calls `fetch`. The create call carries the dev JWT from
  `.env.local` as a bearer token.

```powershell
npm ci
npm run dev        # Vite on 5173, proxies /api to the API on 5049
npm run lint
npm run build      # tsc -b, then vite build
npx vitest run
```
