# Infrastructure stub

Resource-group-scoped Bicep placeholders for a Linux .NET 8 App Service. Replace SKU, naming, and networking with your landing-zone standards.

```bash
az group create -n rg-golden-path-dev -l westeurope
az deployment group create -g rg-golden-path-dev -f main.bicep -p environmentName=dev serviceName=hello-service
```

Validate locally when the Bicep CLI is installed:

```bash
bicep build main.bicep
```