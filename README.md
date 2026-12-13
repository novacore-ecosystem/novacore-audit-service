# novacore-audit-service

Central audit log of NovaCore: consumes audit events from the services, stores them, lets operators follow how data changed and clean up what is too old.

## Run locally

Needs the .NET 10 SDK, MongoDB and Kafka, and access to the `github-nova` package feed.

```bash
dotnet run --project src/NovaCore.Audit.DbMigrator
dotnet run --project src/NovaCore.Audit.API
dotnet test
```
