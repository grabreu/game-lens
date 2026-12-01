@description('Location for all resources.')
param location string

@description('Tags applied to every resource.')
param tags object

@description('Image reference, tag or digest.')
param image string

param embeddingDimensions int

var acrPullRoleId = '7f951dda-4ed3-4680-a7ca-43fe172d538d'
var openAiUserRoleId = '5e0bd9bd-7b93-4f28-af87-19fc36ad61bd'
var cosmosDataContributorRoleId = '00000000-0000-0000-0000-000000000002'

resource cae 'Microsoft.App/managedEnvironments@2026-01-01' existing = {
  name: 'cae-grabreu-prod-brs'
}

resource acr 'Microsoft.ContainerRegistry/registries@2025-04-01' existing = {
  name: 'crgrabreuprod'
}

resource foundry 'Microsoft.CognitiveServices/accounts@2025-06-01' existing = {
  name: 'ais-grabreu-prod-brs'
}

resource cosmos 'Microsoft.DocumentDB/databaseAccounts@2026-03-15' existing = {
  name: 'cosmos-grabreu-prod-brs'
}

resource api 'Microsoft.App/containerApps@2026-01-01' = {
  name: 'ca-gamelens-api-prod-brs'
  location: location
  tags: tags
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    environmentId: cae.id
    workloadProfileName: 'Consumption'
    configuration: {
      ingress: {
        external: true
        targetPort: 8080
        transport: 'auto'
      }
      registries: startsWith(image, '${acr.properties.loginServer}/') ? [
        {
          server: acr.properties.loginServer
          identity: 'system'
        }
      ] : []
    }
    template: {
      containers: [
        {
          name: 'api'
          image: image
          resources: {
            cpu: json('0.25')
            memory: '0.5Gi'
          }
          env: [
            {
              name: 'Cosmos__Endpoint'
              value: cosmos.properties.documentEndpoint
            }
            {
              name: 'Embeddings__Provider'
              value: 'AzureOpenAI'
            }
            {
              name: 'Embeddings__Endpoint'
              value: 'https://${foundry.name}.openai.azure.com/'
            }
            {
              name: 'Embeddings__Model'
              value: 'text-embedding-3-small'
            }
            {
              name: 'Embeddings__Dimensions'
              value: string(embeddingDimensions)
            }
          ]
        }
      ]
      scale: {
        minReplicas: 0
        maxReplicas: 1
      }
    }
  }
}

resource acrPull 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(acr.id, api.id, acrPullRoleId)
  scope: acr
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', acrPullRoleId)
    principalId: api.identity.principalId
    principalType: 'ServicePrincipal'
  }
}

resource openAiUser 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(foundry.id, api.id, openAiUserRoleId)
  scope: foundry
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', openAiUserRoleId)
    principalId: api.identity.principalId
    principalType: 'ServicePrincipal'
  }
}

resource cosmosDataContributor 'Microsoft.DocumentDB/databaseAccounts/sqlRoleAssignments@2026-03-15' = {
  parent: cosmos
  name: guid(cosmos.id, api.id, cosmosDataContributorRoleId)
  properties: {
    roleDefinitionId: '${cosmos.id}/sqlRoleDefinitions/${cosmosDataContributorRoleId}'
    principalId: api.identity.principalId
    scope: '${cosmos.id}/dbs/gamelens'
  }
}
