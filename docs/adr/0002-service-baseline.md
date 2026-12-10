# ADR-0002: HTTP service baseline for every .NET API

- **Status:** Accepted
- **Date:** 2026-12-10
- **Deciders:** platform team (portfolio owner)
- **Consulted:** security, SRE

## Context

On-call engineers and security reviewers lose time when each service answers basic questions differently:
How do I find this request in the logs? What does an error look like? Is it up, or up *and* able to serve?
The same baseline is applied across the sibling portfolio repos (orders, catalog/K8s, observability, AI assist,
OIDC, multi-tenant, payments, GDPR host) so the answer is the same everywhere.

## Decision

Every ASP.NET Core API created from this golden path ships with:

| Concern | Baseline | Where |
|---|---|---|
| Correlation | `X-Correlation-ID` accepted if ≤ 64 chars of `[A-Za-z0-9-_.]`, else generated; echoed on every response; pushed into the log scope as `CorrelationId`; tagged on the request span as `correlation.id` | `Middleware/CorrelationIdMiddleware.cs` |
| Security headers | `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: no-referrer`, `Cross-Origin-Resource-Policy: same-origin`, CSP `default-src 'none'; frame-ancestors 'none'` (Swagger UI exempt) | `Middleware/SecurityHeadersExtensions.cs` |
| Errors | RFC 7807 `application/problem+json` for all 4xx/5xx (`AddProblemDetails`, `UseExceptionHandler`, `UseStatusCodePages`); no stack traces outside Development | `Program.cs` |
| Health | `/health` = liveness, no dependency checks; `/ready` = readiness, checks tagged `ready` | `Program.cs` |
| OpenAPI | Swagger in non-production environments only | `Program.cs` |
| Code | nullable enabled, async + `CancellationToken` end-to-end, DI for all services | `.csproj`, review |
| Container | non-root (`USER $APP_UID`), port 8080 | `Dockerfile` (where present) |
| Repo hygiene | MIT license, `CONTRIBUTING.md`, `CODEOWNERS`, secrets excluded in `.gitignore`, CI on every PR | repo root |

Pipeline order: correlation id → security headers → exception handler / status code pages → authentication →
authorization → rate limiting (when used) → endpoints.

## Options considered

| Option | Pros | Cons |
|---|---|---|
| Copy-in middleware per service (chosen) | zero dependencies, readable, easy to audit | drift risk — mitigated by the CI diff between template and sample |
| Shared internal NuGet package | single source of truth | needs a feed, versioning and release process — overkill for a lab |
| Rely on W3C `traceparent` only | standard, automatic with OpenTelemetry | not human-friendly for support tickets; absent when callers don't trace |

## Consequences

- **Positive:** consistent incident triage and security review across services; tests can assert the baseline.
- **Negative:** copy-in code must be kept in sync (CI diff check covers template vs sample).
- **Accepted risk:** CSP is API-oriented; services that serve HTML must define their own CSP via an ADR.

## Compliance / verification

- `samples/hello-service` tests assert correlation echo, security headers, problem details and `/ready`.
- CI job `template-build` builds the template and fails if its middleware drifts from the sample.
