using GameLens.Embeddings.Contracts;
using GameLens.Games.Data;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Testcontainers.CosmosDb;

namespace GameLens.Games.Tests.Functional;

public sealed class FunctionalTestFixture : IAsyncLifetime
{
    private readonly CosmosDbContainer _container =
        new CosmosDbBuilder("mcr.microsoft.com/cosmosdb/linux/azure-cosmos-emulator:vnext-latest").Build();
    private IHost? _host;

    public IServiceProvider Services => _host!.Services;

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync();

        var builder = Host.CreateApplicationBuilder();
        builder.Configuration["Cosmos:DatabaseName"] = "gamelens";
        builder.Configuration["Cosmos:GamesContainerName"] = "games";
        builder.Configuration["Cosmos:ConnectionString"] = _container.GetConnectionString();

        builder.Services.AddSingleton<IEmbeddingService, FakeEmbeddingService>();

        builder.AddGamesModuleServices();

        _host = builder.Build();

        var options = _host.Services.GetRequiredService<IOptions<CosmosOptions>>().Value;
        var client = _host.Services.GetRequiredService<CosmosClient>();

        var database = await client.CreateDatabaseIfNotExistsAsync(options.DatabaseName);
        var containerProperties = new ContainerProperties(options.GamesContainerName, "/id")
        {
            VectorEmbeddingPolicy = new VectorEmbeddingPolicy(
            [
                new()
                {
                    Path = "/embedding",
                    DataType = VectorDataType.Float32,
                    DistanceFunction = DistanceFunction.Cosine,
                    Dimensions = FakeEmbeddingService.Dimensions
                }
            ])
        };
        containerProperties.IndexingPolicy.VectorIndexes.Add(
            new VectorIndexPath { Path = "/embedding", Type = VectorIndexType.DiskANN });

        await database.Database.CreateContainerIfNotExistsAsync(containerProperties);
    }

    public async ValueTask DisposeAsync()
    {
        _host?.Dispose();
        await _container.DisposeAsync();
    }
}
