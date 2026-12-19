# novacore-audit-service

Central audit log of NovaCore: consumes audit events from the services, stores them, lets operators follow how data changed and clean up what is too old.

## Run locally

Needs the .NET 10 SDK, MongoDB and Kafka, and access to the `github-nova` package feed.

```bash
dotnet run --project src/NovaCore.Audit.DbMigrator
dotnet run --project src/NovaCore.Audit.API
dotnet test
```

## API

| Route | Permission |
|---|---|
| `GET /audit-logs`, `/audit-logs/{id}`, `/audit-logs/history` | `audit:view` |
| `GET /audit-logs/filters`, `/audit-logs/statistics`, `/audit-logs/storage` | `audit:view` |
| `/cleanup-jobs` (create, change, enable, disable, run, delete, preview), `GET /cleanup-runs` | `audit:manage` |
| `/deadletters` (read / retry) | `audit:view` / `audit:manage` |

A token with a tenant sees only that tenant; cleanup and storage are for platform operators.

## Cleanup

Nothing is deleted until an operator creates a job. A job keeps entries for its retention days, optionally only of one service, tenant or record type, and runs on a cron schedule (UTC) or on request. `Cleanup:MinimumRetentionDays` (30) is the shortest retention allowed.

## Deploy

See [deploy/k8s/README.md](deploy/k8s/README.md).

## Tasks
Open and done work is tracked in `Tasks/README.md`.
