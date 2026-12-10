# platform-golden-path

A small, forkable **platform golden path** for teams shipping .NET 8 services on Azure — shaped around patterns common across **India GCC engineering hubs** and **Ireland / US product engineering** (shared CI, health endpoints, infra stubs, opinionated but minimal layout).

> **Honest lab note:** This repository is a personal / learning portfolio artifact. It is **not** affiliated with, endorsed by, or owned by any employer or customer. Names, regions, and patterns are illustrative.

## What's here

| Path | Purpose |
|------|---------|
| `templates/dotnet-service/` | ASP.NET Core 8 API skeleton with the service baseline (`/`, `/health`, `/ready`, correlation id, security headers, problem details) |
| `samples/hello-service/` | Sample service mirroring the template + tests that assert the baseline |
| `infra/` | Resource-group Bicep stub (Linux App Service, health check on `/ready`, mandatory `owner`/`costCenter` tags) |
| `docs/adr/` | ADR template, ADR-0001 (record decisions), ADR-0002 (HTTP service baseline) |
| `.github/CODEOWNERS` | Example ownership routing for pipelines, infra, ADRs and templates |
| `.github/workflows/ci.yml` | Test the sample; build the template and fail on baseline drift; validate Bicep |

Architecture (context, trust boundaries, lab vs production): [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md). The baseline every service gets, and why: [ADR-0002](docs/adr/0002-service-baseline.md).

## 15-minute golden path (team fork)

**0–2 min — Fork & clone**

```bash
git clone https://github.com/<your-org>/platform-golden-path.git
cd platform-golden-path
git checkout -b feature/my-first-service
```

**2–5 min — Scaffold from template**

```bash
cp -r templates/dotnet-service ../my-new-service   # or your internal generator
cd ../my-new-service
# Rename DotnetService.csproj → MyService.csproj and update namespaces if desired
dotnet build && dotnet run
curl -k https://localhost:<port>/health
```

**5–8 min — Prove the sample**

```bash
cd samples/hello-service
dotnet test tests/HelloService.Tests/HelloService.Tests.csproj -c Release
```

**8–12 min — Wire CI**

- Ensure your fork's default branch matches workflow triggers (`main` or `master`).
- Push a branch; confirm the **CI** workflow runs build/test and `bicep build`.

**12–15 min — Infra stub (optional)**

```bash
cd infra
# After az login + resource group exists:
az deployment group create -g rg-<team>-dev -f main.bicep \
  -p environmentName=dev serviceName=my-service location=westeurope owner=team-payments costCenter=cc-1234
```

Use `centralindia` or your GCC-standard region when that is your platform default; use `westeurope` / `northeurope` when aligning with Ireland-adjacent EU footprints — the Bicep is region-agnostic.

## Local requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Azure CLI](https://learn.microsoft.com/cli/azure/install-azure-cli) (optional, for Bicep via `az bicep build`)

## License

MIT — see [LICENSE](LICENSE) (replace with your org standard when forking).

## Portfolio map

This repo is one of ten **portfolio labs for senior cloud / platform roles** (.NET 8, Azure, platform engineering).
Each lab is deliberately scoped and lists its limits; none claims to be a production system.

| Pack | Repo | Focus |
|---|---|---|
| Cloud engineering | [azure-orders-microservice](https://github.com/smarudya/azure-orders-microservice) | Orders API, transactional outbox, Service Bus, problem details |
| Cloud engineering | [dotnet-aci-k8s-lab](https://github.com/smarudya/dotnet-aci-k8s-lab) | Hardened container, Kubernetes probes, HPA, PDB, network policy |
| Cloud engineering | [iac-azure-bicep-terraform](https://github.com/smarudya/iac-azure-bicep-terraform) | Bicep + Terraform, naming and cost-tag conventions, mock-provider tests |
| Cloud engineering | [cloud-observability-demo](https://github.com/smarudya/cloud-observability-demo) | OpenTelemetry, KQL, SLIs/SLOs, burn-rate alerts, incident runbook |
| Cloud engineering | [ai-assist-api-azure](https://github.com/smarudya/ai-assist-api-azure) | Azure OpenAI assist API, per-client rate limits, request size limits |
| Institutional | [entra-oidc-secure-api](https://github.com/smarudya/entra-oidc-secure-api) | Entra ID / OIDC resource server, exact-scope policies, JWKS |
| Institutional | [multi-tenant-saas-dotnet](https://github.com/smarudya/multi-tenant-saas-dotnet) | Tenant isolation, per-tenant quotas and rate limits |
| Institutional | [event-payments-saga](https://github.com/smarudya/event-payments-saga) | Idempotent payments, saga + compensation, outbox, audit |
| Institutional | [gdpr-data-residency-lab](https://github.com/smarudya/gdpr-data-residency-lab) | Fail-closed data residency, PII log redaction |
| Institutional | [platform-golden-path](https://github.com/smarudya/platform-golden-path) | Service template, shared HTTP baseline (ADR-0002), CODEOWNERS |

Every ASP.NET Core API in the portfolio follows the same HTTP baseline: `X-Correlation-ID`, security headers,
RFC 7807 problem details and `/health` + `/ready` probes
([ADR-0002](https://github.com/smarudya/platform-golden-path/blob/main/docs/adr/0002-service-baseline.md)).
