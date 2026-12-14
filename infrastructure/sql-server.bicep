param location string = resourceGroup().location
param sqlServerName string = 'sqlserver-${uniqueString(resourceGroup().id)}'
param databaseName string = 'enrollmentDb'
param administratorLogin string = 'sqladmin'
@secure()
param sqlAdminPassword string
param armDeployerLoginName string
param armDeployerObjectId string

resource sqlServer 'Microsoft.Sql/servers@2023-08-01-preview' = {
  name: sqlServerName
  location: location
  properties: {
    administratorLogin: administratorLogin
    administratorLoginPassword: sqlAdminPassword
    version: '12.0'
    publicNetworkAccess: 'Enabled'
    administrators: {
      administratorType: 'ActiveDirectory'
      principalType: 'Application' // Use 'Application' for Managed Identities & Service Principals
      login: armDeployerLoginName
      sid: armDeployerObjectId
      tenantId: subscription().tenantId
      azureADOnlyAuthentication: false // Set to true if you want to disable SQL password auth completely
    }
  }
}

resource sqlDatabase 'Microsoft.Sql/servers/databases@2023-08-01-preview' = {
  parent: sqlServer
  name: databaseName
  location: location
  sku: {
    name: 'GP_S_Gen5_1'
    tier: 'GeneralPurpose'
    family: 'Gen5'
    capacity: 1
  }
}

resource allowAllAzureIPs 'Microsoft.Sql/servers/firewallRules@2023-08-01-preview' = {
  parent: sqlServer
  name: 'AllowAllWindowsAzureIps'
  properties: {
    startIpAddress: '0.0.0.0'
    endIpAddress: '0.0.0.0'
  }
}

output sqlServerName string = sqlServer.name
output sqlDatabaseName string = sqlDatabase.name