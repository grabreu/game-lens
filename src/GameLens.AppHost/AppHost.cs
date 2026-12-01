var builder = DistributedApplication.CreateBuilder(args);

var cosmos = builder.AddAzureCosmosDB("cosmos")
    .RunAsEmulator(emulator => emulator.WithLifetime(ContainerLifetime.Persistent));

var gamesDb = cosmos.AddCosmosDatabase("gamelens");
gamesDb.AddContainer("games", "/id");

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
    .WithEnvironment("Embeddings__Dimensions", "768")
    .WaitFor(gamesDb)
    .WaitFor(embedding);

var app = builder.Build();

await app.RunAsync();
