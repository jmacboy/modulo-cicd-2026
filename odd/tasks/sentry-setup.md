# Feature: sentry-setup

## Objective

Instrument both apps with Sentry (errors, tracing, logs; Session Replay for the client) and
verify that a real error reaches Sentry from each.

## Why

No error monitoring exists today; production failures are only visible in container logs.

## Scope

- `inventory-project/src/Inventory.WebApi` -> Sentry project `nur-pp/inventory-server`
  (dotnet-aspnetcore).
- `react-client` -> Sentry project `nur-pp/inventory-frontend` (javascript-react).

## Constraints

- DSN read from environment: `SENTRY_DSN` (.NET), `VITE_SENTRY_DSN` (Vite). No `.env` files
  committed.
- Trace sample rate: `1.0` in Development, `0.1` otherwise.
- Temporary `/sentry-test-error` triggers are removed after verification.
- Domain/Application layers stay free of Sentry references (WebApi only).

## Tasks

- [x] T1 .NET: add `Sentry.AspNetCore` to WebApi, configure in `Program.cs`, local DSN.
- [x] T2 React: add `@sentry/react`, init in the entry file, tracing + replay + logs, local DSN.
- [x] T3 Verify a test error from each app reaches Sentry, then remove the triggers.
- [x] T4 Production: DSN, sample rate, `release`, `environment` in deploy config (user consent).
- [ ] T5 Readable production stack traces: source maps upload for the React build.

## Acceptance criteria

- Both apps build; existing unit tests pass.
- One verification issue per Sentry project, seen by the user (title, message, URL).

## Checks

- `dotnet build --no-restore` (inventory-project), `dotnet test Inventory.Tests`.
- `yarn build`, `yarn lint` (react-client).

## Delivery

Strategy: `ask-on-risk`. Forecast: about 150 authored changed lines.

## Progress

- Worktree `../repo-worktrees/sentry-setup`, branch `feat/sentry-setup` from `origin/main`
  (273ed01), bootstrapped.
- T1+T2 route: delegated direct (writer trigger: 2+ non-trivial files across two packages).
- T1 done: `Sentry.AspNetCore` 7.1.0 (latest stable on NuGet); `UseSentry` in `Program.cs`
  (environment from host, traces 1.0 dev / 0.1 otherwise, `EnableLogs`, no PII); `SENTRY_DSN` in
  the Development launch profiles; temporary `GET /sentry-test-error` (Development only). CORS
  already uses `AllowAnyHeader()`, so `sentry-trace` and `baggage` pass.
- T2 done: `@sentry/react` 11.20.0; `src/instrument.js` imported first in `src/main.jsx`, React 19
  root error hooks via `Sentry.reactErrorHandler`; `tracePropagationTargets` uses `localhost` plus
  `VITE_API_URL ?? https://localhost:7297` (same as `ItemService`); `.env.local` (ignored by
  `*.local`); temporary DEV-only "Sentry test error" button in `App.jsx`. `enableLogs` omitted:
  the option no longer exists in SDK 11 (logs need no configuration per the docs).
- Checks (observed): `dotnet build --no-restore` 0 errors (29 pre-existing warnings, none in
  WebApi); `dotnet test Inventory.Tests` 40/40 passed; `yarn lint` clean; `yarn build` OK
  (chunk-size warning only); `.env.local` absent from `git status`.

- T3 done (inline): API run with Docker Compose (local `dotnet run` lacks the `.env` DB
  password), client with `yarn dev`. Confirmed `INVENTORY-SERVER-3` and `INVENTORY-FRONTEND-1`.
  Triggers removed; `App.jsx` back to its `origin/main` content.
- T4 done (inline, user asked to add it to prod compose): `prod-compose.yml` passes `SENTRY_DSN`
  (server `.env`), `SENTRY_ENVIRONMENT: production`, `SENTRY_RELEASE: ${IMAGE_TAG}`. Production
  runs the API as `Development` (migrations on startup), so `Program.cs` takes the Sentry
  environment from `SENTRY_ENVIRONMENT` when set and keys the 0.1 sample rate on it. Client DSN and
  release are build args (`main.yml` uses `vars.PROD_SENTRY_DSN_CLIENT` and the short SHA).
  `docker-compose.yml` passes the same variables for local runs.
- Checks after T3/T4 (observed): `dotnet build --no-restore` 0 errors; `dotnet test
  Inventory.Tests` 40/40; `yarn lint` clean; `yarn build` OK; `docker compose -f
  prod-compose.yml config` renders the three Sentry variables.
- Pending outside the repo (user): `SENTRY_DSN` in the server `.env`; repository variable
  `PROD_SENTRY_DSN_CLIENT`.
- Not committed: AGENTS.md says commit only when asked.

- T5 deferred by the user: production client stack traces stay minified until source maps are
  uploaded.

## Next step

Open the PR. Follow-up: T5 source maps upload (needs a `SENTRY_AUTH_TOKEN` CI secret).
