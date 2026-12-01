using Microsoft.Azure.Cosmos;

var builder = DistributedApplication.CreateBuilder(args);

var cosmos = builder.AddAzureCosmosDB("cosmos")
    .RunAsEmulator(emulator => emulator.WithLifetime(ContainerLifetime.Persistent));

var gamesDb = cosmos.AddCosmosDatabase("gamelens");
const int embeddingDimensions = 768;

var games = gamesDb.AddContainer("games", "/id");
games.Resource.ContainerProperties.VectorEmbeddingPolicy = new VectorEmbeddingPolicy(
    [
        new()
        {
            Path = "/embedding",
            DataType = VectorDataType.Float32,
            DistanceFunction = DistanceFunction.Cosine,
            Dimensions = embeddingDimensions
        }
    ]);
games.Resource.ContainerProperties.IndexingPolicy.VectorIndexes.Add(
    new VectorIndexPath { Path = "/embedding", Type = VectorIndexType.DiskANN });

const string embeddingModel = "nomic-embed-text";

var ollama = builder.AddOllama("ollama")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithDataVolume();
var embedding = ollama.AddModel(embeddingModel);

builder.AddDotnetProject("api", "../GameLens.Api/GameLens.Api.csproj")
    .WithEnvironment("Cosmos__ConnectionString", cosmos.Resource.ConnectionStringExpression)
    .WithEnvironment("Embeddings__Provider", "Ollama")
    .WithEnvironment("Embeddings__Endpoint", ReferenceExpression.Create($"{ollama.GetEndpoint("http")}/v1/"))
    .WithEnvironment("Embeddings__Model", embeddingModel)
    .WithEnvironment("Embeddings__Dimensions", embeddingDimensions.ToString())
    .WaitFor(gamesDb)
    .WaitFor(embedding);

var app = builder.Build();

await app.RunAsync();
