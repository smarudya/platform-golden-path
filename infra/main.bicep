@description('Azure region (e.g. westeurope for Ireland-adjacent EU footprint, centralindia for GCC)')
param location string = resourceGroup().location

@description('Environment label: dev | staging | prod')
param environmentName string = 'dev'

@description('Logical service name used in resource naming')
param serviceName string = 'hello-service'

@description('Owning team (mandatory cost-allocation tag)')
@minLength(2)
param owner string

@description('Cost center (mandatory cost-allocation tag)')
@minLength(2)
param costCenter string

var namePrefix = '${serviceName}-${environmentName}'
var tags = {
  platform: 'golden-path'
  service: serviceName
  environment: environmentName
  owner: owner
  costCenter: costCenter
  managedBy: 'bicep-stub'
}

// Placeholders — wire App Service Plan + Web App in your org’s landing zone.
resource appServicePlan 'Microsoft.Web/serverfarms@2023-12-01' = {
  name: '${namePrefix}-plan'
  location: location
  sku: {
    name: 'B1'
    tier: 'Basic'
  }
  kind: 'linux'
  properties: {
    reserved: true
  }
  tags: tags
}

resource webApp 'Microsoft.Web/sites@2023-12-01' = {
  name: '${namePrefix}-app'
  location: location
  kind: 'app,linux'
  properties: {
    serverFarmId: appServicePlan.id
    httpsOnly: true
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|8.0'
      alwaysOn: false
      ftpsState: 'Disabled'
      minTlsVersion: '1.2'
      // Readiness endpoint from the service baseline (ADR-0002); unhealthy instances leave rotation.
      healthCheckPath: '/ready'
    }
  }
  tags: tags
}

output webAppName string = webApp.name
output webAppDefaultHostName string = webApp.properties.defaultHostName