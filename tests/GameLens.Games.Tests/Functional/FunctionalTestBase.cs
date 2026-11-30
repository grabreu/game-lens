using GameLens.Games.Data;
using GameLens.Games.Models;
using Mediator;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.DependencyInjection;

namespace GameLens.Games.Tests.Functional;

[Collection(nameof(FunctionalTestCollection))]
public abstract class FunctionalTestBase(FunctionalTestFixture fixture)
{
    protected async ValueTask<TResponse> SendAsync<TResponse>(ICommand<TResponse> command)
    {
        using var scope = fixture.Services.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();
        return await sender.Send(command, TestContext.Current.CancellationToken);
    }

    protected async ValueTask<TResponse> SendAsync<TResponse>(IQuery<TResponse> query)
    {
        using var scope = fixture.Services.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();
        return await sender.Send(query, TestContext.Current.CancellationToken);
    }

    protected async ValueTask<Game> GetSavedGameAsync(Guid id)
    {
        var containers = fixture.Services.GetRequiredService<CosmosContainers>();

        var key = id.ToString();
        var response = await containers.Games.ReadItemAsync<Game>(
            key,
            new PartitionKey(key),
            cancellationToken: TestContext.Current.CancellationToken);
        return response.Resource;
    }

    protected async ValueTask<Game> CreateGameAsync(Action<Game>? configure = null)
    {
        var containers = fixture.Services.GetRequiredService<CosmosContainers>();

        var game = new Game
        {
            Id = Guid.CreateVersion7(),
            Title = "Elden Ring",
            Description = "Open world action RPG.",
            Year = 2022,
            Genres = ["action rpg"],
            Platforms = ["pc", "ps5"],
            Developers = ["fromsoftware"],
            Publishers = ["bandai namco", "fromsoftware"]
        };

        configure?.Invoke(game);

        await containers.Games.CreateItemAsync(
            game,
            new PartitionKey(game.Id.ToString()),
            cancellationToken: TestContext.Current.CancellationToken);

        return game;
    }
}
