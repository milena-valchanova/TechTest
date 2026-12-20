param location string = resourceGroup().location
param appServiceAppName string = 'tech-test-launch-${uniqueString(resourceGroup().id)}'

param sqlServerName string = 'tech-test-db-eu-${uniqueString(resourceGroup().id)}'
param databaseName string = 'user_management_db'

@secure()
param sqlAdminPassword string
param sqlAdminUsername string = 'sqlAdminUsername'

module appService 'modules/appService.bicep' = {
  name: 'appService'
  params: {
    location: location
    appServiceAppName: appServiceAppName
  }
}

module sqlDatabase 'modules/sqlDatabase.bicep' = {
    name: 'sqlDatabase'
    params: {
        location: location
        sqlServerName: sqlServerName
        databaseName: databaseName
        sqlAdminPassword: sqlAdminPassword
        sqlAdminUsername: sqlAdminUsername
    }
}

output appServiceAppHostName string = appService.outputs.appServiceAppHostName
output sqlServerFqdn string = sqlDatabase.outputs.sqlServerFqdn
output databaseName string = sqlDatabase.outputs.databaseName
