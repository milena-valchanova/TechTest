param location string = resourceGroup().location
param appServiceAppName string = 'tech-test-launch-${uniqueString(resourceGroup().id)}'

module appService 'modules/appService.bicep' = {
  name: 'appService'
  params: {
    location: location
    appServiceAppName: appServiceAppName
  }
}

output appServiceAppHostName string = appService.outputs.appServiceAppHostName
