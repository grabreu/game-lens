param location string = 'brazilsouth'

@description('Image reference, tag or digest. Required on every deploy so a redeploy does not revert the image published by CD.')
param image string

@description('Dimensions of the embedding model; must match Embeddings:Dimensions.')
param embeddingDimensions int = 1536

var tags = {
  project: 'gamelens'
  env: 'prod'
  owner: 'grabreu'
}

module cosmos 'modules/cosmos.bicep' = {
  name: 'cosmos-deploy'
  params: {
    embeddingDimensions: embeddingDimensions
  }
}

module api 'modules/container-app.bicep' = {
  name: 'api-deploy'
  params: {
    location: location
    tags: tags
    image: image
    embeddingDimensions: embeddingDimensions
  }
  dependsOn: [
    cosmos
  ]
}
