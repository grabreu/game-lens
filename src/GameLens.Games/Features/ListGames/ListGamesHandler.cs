using Desfecho;
using GameLens.Games.Contracts;
using GameLens.Games.Data;
using GameLens.Games.Models;
using Mediator;
using Microsoft.Azure.Cosmos;

namespace GameLens.Games.Features.ListGames;

public sealed class ListGamesHandler(CosmosContainers containers)
    : IQueryHandler<ListGamesQuery, Result<GamesPageDto>>
{
    public async ValueTask<Result<GamesPageDto>> Handle(ListGamesQuery query, CancellationToken cancellationToken)
    {
        var options = new QueryRequestOptions { MaxItemCount = query.PageSize };

        var definition = query.Title is null
            ? new QueryDefinition("SELECT * FROM c ORDER BY c.title, c.id")
            : new QueryDefinition("SELECT * FROM c WHERE CONTAINS(c.title, @title, true) ORDER BY c.title, c.id")
                .WithParameter("@title", query.Title.Trim());

        using var iterator = containers.Games.GetItemQueryIterator<Game>(
            definition,
            query.ContinuationToken,
            options);

        var page = await iterator.ReadNextAsync(cancellationToken);

        var items = page
            .Select(game => new GameDto(
                game.Id,
                game.Title,
                game.Description,
                game.Year,
                game.Genres,
                game.Platforms,
                game.Developers,
                game.Publishers))
            .ToList();

        return new GamesPageDto(items, page.ContinuationToken);
    }
}
