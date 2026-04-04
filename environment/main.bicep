param vaults_mbckv_name string = 'mbckv'
param configurationStores_mbcac_name string = 'mbcac'

resource configurationStores_mbcac_name_resource 'Microsoft.AppConfiguration/configurationStores@2025-06-01-preview' = {
  name: configurationStores_mbcac_name
  location: 'brazilsouth'
  sku: {
    name: 'standard'
  }
  properties: {
    encryption: {}
    disableLocalAuth: false
    softDeleteRetentionInDays: 2
    defaultKeyValueRevisionRetentionPeriodInSeconds: 172800
    enablePurgeProtection: false
    dataPlaneProxy: {
      authenticationMode: 'Pass-through'
      privateLinkDelegation: 'Disabled'
    }
    telemetry: {}
    azureFrontDoor: {}
  }
}

resource vaults_mbckv_name_resource 'Microsoft.KeyVault/vaults@2025-05-01' = {
  name: vaults_mbckv_name
  location: 'brazilsouth'
  properties: {
    sku: {
      family: 'A'
      name: 'Standard'
    }
    tenantId: '739977a6-2102-4aa7-b9b0-0740f5c931c3'
    networkAcls: {
      bypass: 'None'
      defaultAction: 'Allow'
      ipRules: []
      virtualNetworkRules: []
    }
    accessPolicies: []
    enabledForDeployment: false
    enabledForDiskEncryption: false
    enabledForTemplateDeployment: false
    enableSoftDelete: true
    softDeleteRetentionInDays: 7
    enableRbacAuthorization: true
    vaultUri: 'https://${vaults_mbckv_name}.vault.azure.net/'
    provisioningState: 'Succeeded'
    publicNetworkAccess: 'Enabled'
  }
}

resource vaults_mbckv_name_RestApi_RemoteConfig_Secret 'Microsoft.KeyVault/vaults/secrets@2025-05-01' = {
  parent: vaults_mbckv_name_resource
  name: 'RestApi-RemoteConfig-Secret'
  location: 'brazilsouth'
  properties: {
    attributes: {
      enabled: true
    }
  }
}
