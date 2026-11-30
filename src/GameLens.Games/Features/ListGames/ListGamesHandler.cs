using System.Net;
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

        try
        {
            using var iterator = containers.Games.GetItemQueryIterator<Game>(
                new QueryDefinition("SELECT * FROM c ORDER BY c.title"),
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
        catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.BadRequest)
        {
            return Result.Invalid(nameof(ListGamesQuery.ContinuationToken), "The continuation token is not valid.");
        }
    }
}
