# novacore-audit-service

Central audit log of NovaCore: consumes audit events from the services, stores them, lets operators follow how data changed and clean up what is too old.

## Place in NovaCore
**Serves:** operators in `nova-console` and, per tenant, admins in `nova-account`, who need to see who changed what and when.
**Does not own:** producing the events; every other service publishes them.
**Used by:** consumes audit events from all services, read by the two apps above.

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
| `GET /audit-logs`, `/audit-logs/{id}`, `/audit-logs/history` | `audit-service:audit-logs:view` |
| `GET /audit-logs/filters`, `/audit-logs/statistics`, `/audit-logs/storage` | `audit-service:audit-logs:view` |
| `/cleanup-jobs` (create, change, enable, disable, run, delete, preview), `GET /cleanup-runs` | `audit-service:audit-logs:manage` |
| `/deadletters` (read / retry) | `audit-service:audit-logs:view` / `audit-service:audit-logs:manage` |

A token with a tenant sees only that tenant; cleanup and storage are for platform operators.

## Cleanup

Nothing is deleted until an operator creates a job. A job keeps entries for its retention days, optionally only of one service, tenant or record type, and runs on a cron schedule (UTC) or on request. `Cleanup:MinimumRetentionDays` (30) is the shortest retention allowed.

## Deploy

See [deploy/k8s/README.md](deploy/k8s/README.md).

## Tasks
Open and done work is tracked in `Tasks/README.md`.
