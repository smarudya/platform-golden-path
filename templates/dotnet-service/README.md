# dotnet-service template

Minimal ASP.NET Core 8 Web API skeleton for platform golden-path forks.

## Includes

- Minimal APIs with OpenAPI (development)
- `GET /` — service identity payload
- `GET /health` — liveness (no dependency checks)
- `GET /ready` — readiness (health checks tagged `ready`)
- `X-Correlation-ID` propagation, baseline security headers, RFC 7807 problem details — see [ADR-0002](../../docs/adr/0002-service-baseline.md)

When renaming, also update the `Middleware` namespaces (`DotnetService.Middleware`).

## Use

Copy this folder (or run your internal scaffold script) into a new service repo, rename the `.csproj`, and extend endpoints from `Program.cs`.

```bash
dotnet build
dotnet run --project DotnetService.csproj
curl https://localhost:7xxx/health
```