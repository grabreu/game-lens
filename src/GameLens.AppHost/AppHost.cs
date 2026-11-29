var builder = DistributedApplication.CreateBuilder(args);

var cosmos = builder.AddAzureCosmosDB("cosmos")
    .RunAsEmulator(emulator => emulator.WithLifetime(ContainerLifetime.Persistent));

var gamesDb = cosmos.AddCosmosDatabase("gamelens");
gamesDb.AddContainer("games", "/id");

builder.AddDotnetProject("api", "../GameLens.Api/GameLens.Api.csproj")
    .WithEnvironment("Cosmos__ConnectionString", cosmos.Resource.ConnectionStringExpression)
    .WaitFor(gamesDb);

var app = builder.Build();

await app.RunAsync();
