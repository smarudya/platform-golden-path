# dotnet-service template

Minimal ASP.NET Core 8 Web API skeleton for platform golden-path forks.

## Includes

- Minimal APIs with OpenAPI (development)
- `GET /` — service identity payload
- `GET /health` — ASP.NET Core health checks

## Use

Copy this folder (or run your internal scaffold script) into a new service repo, rename the `.csproj`, and extend endpoints from `Program.cs`.

```bash
dotnet build
dotnet run --project DotnetService.csproj
curl https://localhost:7xxx/health
```