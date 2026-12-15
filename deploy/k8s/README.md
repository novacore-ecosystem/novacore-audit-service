# Kubernetes deployment

Kustomize manifests for the API and the database migrator. Kafka, MongoDB, Vault and an NGINX ingress controller must already exist. Needs Kubernetes 1.30 or later.

```
base/api          Deployment, Service, NetworkPolicy
base/migrator     Job that creates indexes and publishes permissions
overlays/<env>/   vault (where secrets are), api, migrator
```

## Before the first deployment

1. Replace the example hosts, Vault address and image names in `overlays/<env>`.
2. Build and push both images with an immutable tag.

## Vault secrets

Paths `nova-core/<env>/backend/common` then `nova-core/<env>/backend/audit-service` (KV v2 mount `nova-core`, set as `Vault__Paths__0` and `Vault__Paths__1`); the later path wins. Keys use `__` for nesting. A Vault value overrides an environment variable of the same name.

Every `{{name}}` value of `appsettings.json` must be supplied, otherwise startup stops and lists the missing keys.

| Key | Value |
|---|---|
| `ConnectionStrings__MongoDB` | Audit log, cleanup jobs, inbox and outbox |
| `Kafka__BootstrapServers` | Brokers |
| `Jwt__SecretKey`, `Jwt__Issuer`, `Jwt__Audience` | Access tokens (key of 32+ characters) |
| `Logging__Seq__Url`, `Tracing__Endpoint` | Log and trace collectors |
| `Actors__Enabled`, `Actors__Address`, `Actors__ServiceKey` | Actor names from the gRPC user service; optional |
| `Cleanup__Enabled`, `Cleanup__MinimumRetentionDays` | Cleanup of old entries; a job cannot keep less than the minimum |

## Deploy

Once per environment (the namespace and the Vault token are never committed):

```bash
kubectl create namespace nova-dev
kubectl -n nova-dev create secret generic audit-service-vault-token --from-literal=token="$VAULT_TOKEN"
kubectl -n nova-dev create secret tls audit-service-tls --cert=tls.crt --key=tls.key
```

Every release, migrator first:

```bash
kubectl -n nova-dev delete job audit-migrator --ignore-not-found
kubectl apply -k deploy/k8s/overlays/dev/migrator
kubectl -n nova-dev wait --for=condition=complete job/audit-migrator --timeout=10m
kubectl apply -k deploy/k8s/overlays/dev/api
kubectl -n nova-dev rollout status deployment/audit-service
```

If `wait` fails, read `kubectl -n nova-dev logs job/audit-migrator` and do not roll out the API.

## Known limits

- Cleanup deletes for good: keep database backups if older entries may ever be needed.
- Outgoing traffic is not restricted, because dependency addresses differ per cluster.
- The Vault token is a long-lived Secret; renew and rotate it.
