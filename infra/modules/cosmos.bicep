@description('Dimensions of the embedding model; must match Embeddings:Dimensions.')
param embeddingDimensions int = 1536

resource account 'Microsoft.DocumentDB/databaseAccounts@2026-03-15' existing = {
  name: 'cosmos-grabreu-prod-brs'
}

resource database 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases@2026-03-15' = {
  parent: account
  name: 'gamelens'
  properties: {
    resource: {
      id: 'gamelens'
    }
  }
}

resource games 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases/containers@2026-03-15' = {
  parent: database
  name: 'games'
  properties: {
    resource: {
      id: 'games'
      partitionKey: {
        paths: [
          '/id'
        ]
        kind: 'Hash'
        version: 2
      }
      vectorEmbeddingPolicy: {
        vectorEmbeddings: [
          {
            path: '/embedding'
            dataType: 'float32'
            dimensions: embeddingDimensions
            distanceFunction: 'cosine'
          }
        ]
      }
      fullTextPolicy: {
        defaultLanguage: 'en-US'
        fullTextPaths: [
          {
            path: '/title'
            language: 'en-US'
          }
          {
            path: '/description'
            language: 'en-US'
          }
        ]
      }
      indexingPolicy: {
        indexingMode: 'consistent'
        automatic: true
        includedPaths: [
          {
            path: '/*'
          }
        ]
        excludedPaths: [
          {
            path: '/"_etag"/?'
          }
          {
            path: '/embedding/*'
          }
        ]
        compositeIndexes: [
          [
            {
              path: '/title'
              order: 'ascending'
            }
            {
              path: '/id'
              order: 'ascending'
            }
          ]
        ]
        vectorIndexes: [
          {
            path: '/embedding'
            type: 'quantizedFlat'
          }
        ]
        fullTextIndexes: [
          {
            path: '/title'
          }
          {
            path: '/description'
          }
        ]
      }
    }
    options: {
      throughput: 400
    }
  }
}
