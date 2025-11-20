param envFullName string

param gitHubUserName string
@secure()
param gitHubContainerRegistryPassword string
@secure()
param gitHubGetDataPat string

param gitHubOrganizationName string

param mockMode string = '1'

param logAnalyticsWorkspaceName string = 'log-${envFullName}'
param appInsightsNameApp string = 'appi-${envFullName}-app'
param hostingPlanNameApp string = 'ase-${envFullName}-app'
param appServiceName string = 'asp-${envFullName}'

param location string = resourceGroup().location

// LogAnalyticsWorkspace
resource logAnalyticsWorkspace 'Microsoft.OperationalInsights/workspaces@2025-02-01' = {
  name: logAnalyticsWorkspaceName
  location: location
  properties: any({
    retentionInDays: 30
    features: {
      searchVersion: 1
      legacy: 0
      enableLogAccessUsingOnlyResourcePermissions: true
    }
    sku: {
      name: 'PerGB2018'
    }
  })
}

// AppService Application Insights
resource appInsightsApp 'Microsoft.Insights/components@2020-02-02' = {
  name: appInsightsNameApp
  location: location
  kind: 'web'
  properties: { 
    Application_Type: 'web'
    WorkspaceResourceId:logAnalyticsWorkspace.id
  }
}

// App Service Plan
resource hostingPlanApp  'Microsoft.Web/serverfarms@2024-11-01' = {
  name: hostingPlanNameApp
  location: location
  sku: {
    name: 'F1'
    tier: 'Free'
    size: 'F1'
    family: 'F'
    capacity: 1
  }
  kind: 'linux'
  properties: {
    reserved: true // for Linux
  }
}

// App Service
resource appService 'Microsoft.Web/sites@2024-11-01' = {
  name: appServiceName
  location: location
  kind: 'app,linux,container'
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    serverFarmId: hostingPlanApp.id
    siteConfig: {
      appSettings: [
        {
          name: 'APPINSIGHTS_INSTRUMENTATIONKEY'
          value: appInsightsApp.properties.InstrumentationKey
        }
        {
          name: 'APPINSIGHTS_PROFILERFEATURE_VERSION'
          value: '1.0.0'
        }
        {
          name: 'APPINSIGHTS_SNAPSHOTFEATURE_VERSION'
          value: '1.0.0'
        }
        {
          name: 'APPLICATIONINSIGHTS_CONFIGURATION_CONTENT'
          value: ''
        }
        {
          name: 'APPLICATIONINSIGHTS_CONNECTION_STRING'
          value: appInsightsApp.properties.ConnectionString
        }
        {
          name: 'ApplicationInsightsAgent_EXTENSION_VERSION'
          value: '~3'
        }
        {
          name: 'DiagnosticServices_EXTENSION_VERSION'
          value: '~3'
        }
        {
          name: 'DOCKER_REGISTRY_SERVER_PASSWORD'
          value: '${gitHubContainerRegistryPassword}'
        }
        {
          name: 'DOCKER_REGISTRY_SERVER_URL'
          value: 'https://ghcr.io'
        }
        {
          name: 'DOCKER_REGISTRY_SERVER_USERNAME'
          value: '${gitHubUserName}'
        }
        {
          name: 'InstrumentationEngine_EXTENSION_VERSION'
          value: 'disabled'
        }
        {
          name: 'APIURL'
          value: 'https://api.github.com/graphql'
        }
        {
          name: 'ORGANIZATION'
          value: '${gitHubOrganizationName}'
        }
        {
          name: 'PAT'
          value: '${gitHubGetDataPat}'
        }
        {
          name: 'MOCK_MODE'
          value: '${mockMode}'
        }
        {
          name: 'SnapshotDebugger_EXTENSION_VERSION'
          value: 'disabled'
        }
        {
          name: 'TZ'
          value: 'Asia/Tokyo'
        }
        {
          name: 'WEBSITES_ENABLE_APP_SERVICE_STORAGE'
          value: 'false'
        }
        {
          name: 'WEBSITES_PORT'
          value: '8080'
        }
        {
          name: 'XDT_MicrosoftApplicationInsights_BaseExtensions'
          value: 'disabled'
        }
        {
          name: 'XDT_MicrosoftApplicationInsights_Mode'
          value: 'recommended'
        }
        {
          name: 'XDT_MicrosoftApplicationInsights_PreemptSdk'
          value: 'disabled'
        }
      ]
      linuxFxVersion: 'DOCKER|ghcr.io/${gitHubUserName}/gh-rankings-prod:latest'
      ftpsState: 'FtpsOnly'
      minTlsVersion: '1.2'
      scmMinTlsVersion: '1.2'
      keyVaultReferenceIdentity: 'SystemAssigned'
      http20Enabled: true
    }
    httpsOnly: true
  }
}
