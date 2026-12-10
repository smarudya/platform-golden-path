# Architecture — platform-golden-path

> Portfolio lab for senior cloud / platform roles. A paved road for .NET 8 services on Azure; not an internal developer platform product.

## 1. Context

```mermaid
flowchart LR
    Team([product team]) -->|fork / copy| GP[platform-golden-path]
    GP -->|templates/dotnet-service| Svc[new service repo]
    Svc -->|CI: build, test| GHA[GitHub Actions]
    Svc -->|infra/main.bicep| Azure[(Azure App Service<br/>landing zone)]
    Platform([platform team]) -->|CODEOWNERS, ADRs| GP
```

## 2. What the golden path provides

| Layer | Asset | Enforced by |
|---|---|---|
| Service code | `templates/dotnet-service` with the HTTP baseline (correlation id, security headers, problem details, `/health` + `/ready`) | ADR-0002, sample tests, CI template build + drift diff |
| Reference | `samples/hello-service` with integration tests | CI `build-test` |
| Infrastructure | `infra/main.bicep`: HTTPS-only, TLS 1.2, FTPS off, health check on `/ready`, mandatory `owner`/`costCenter` tags | `az bicep build` in CI |
| Governance | `docs/adr/` (template + ADR-0001, ADR-0002), `.github/CODEOWNERS` example | branch protection + code-owner review |

## 3. Trust boundaries

| Boundary | Control in the template | Left to the adopting team |
|---|---|---|
| Internet → service | HTTPS-only App Service, security headers, problem details without stack traces | WAF / Front Door, authentication (see `entra-oidc-secure-api`) |
| CI → Azure | CI only builds and validates; no credentials | OIDC federated deploy with environment approvals |
| Repo changes | CODEOWNERS on `.github/`, `infra/`, `docs/adr/`, `templates/` | real team handles and branch protection |

## 4. Lab vs production

| Area | Lab | Production platform |
|---|---|---|
| Scaffolding | copy the folder | `dotnet new` template pack or Backstage software template |
| Baseline code | copied middleware + CI drift check | versioned internal NuGet package |
| Infra | single Bicep stub | landing-zone modules, policy assignments, private networking |
| Delivery | build + test | build, scan (SAST, SCA, container), sign, deploy with approvals |
