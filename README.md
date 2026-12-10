# platform-golden-path

A small, forkable **platform golden path** for teams shipping .NET 8 services on Azure — shaped around patterns common across **India GCC engineering hubs** and **Ireland / US product engineering** (shared CI, health endpoints, infra stubs, opinionated but minimal layout).

> **Honest lab note:** This repository is a personal / learning portfolio artifact. It is **not** affiliated with, endorsed by, or owned by any employer or customer. Names, regions, and patterns are illustrative.

## What's here

| Path | Purpose |
|------|---------|
| `templates/dotnet-service/` | Minimal ASP.NET Core 8 API skeleton (`/`, `/health`) |
| `samples/hello-service/` | Sample service mirroring the template + tests |
| `infra/` | Resource-group Bicep stub (Linux App Service placeholders) |
| `.github/workflows/ci.yml` | Build & test the sample; validate Bicep |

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
  -p environmentName=dev serviceName=my-service location=westeurope
```

Use `centralindia` or your GCC-standard region when that is your platform default; use `westeurope` / `northeurope` when aligning with Ireland-adjacent EU footprints — the Bicep is region-agnostic.

## Local requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Azure CLI](https://learn.microsoft.com/cli/azure/install-azure-cli) (optional, for Bicep via `az bicep build`)

## License

MIT (or replace with your org standard when forking).