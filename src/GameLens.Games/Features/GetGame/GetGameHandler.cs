using System.Net;
using Desfecho;
using GameLens.Games.Contracts;
using GameLens.Games.Data;
using GameLens.Games.Models;
using Mediator;
using Microsoft.Azure.Cosmos;

namespace GameLens.Games.Features.GetGame;

public sealed class GetGameHandler(CosmosContainers containers) : IQueryHandler<GetGameQuery, Result<GameDto>>
{
    public async ValueTask<Result<GameDto>> Handle(GetGameQuery query, CancellationToken cancellationToken)
    {
        var id = query.GameId.ToString();

        try
        {
            var response = await containers.Games.ReadItemAsync<Game>(
                id,
                new PartitionKey(id),
                cancellationToken: cancellationToken);
            var game = response.Resource;
            return new GameDto(
                game.Id,
                game.Title,
                game.Description,
                game.Year,
                game.Genres,
                game.Platforms,
                game.Developers,
                game.Publishers);
        }
        catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            return Result.NotFound("Game not found.");
        }
    }
}
