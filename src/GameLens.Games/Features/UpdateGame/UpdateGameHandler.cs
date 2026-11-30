using System.Net;
using Desfecho;
using GameLens.Games.Contracts;
using GameLens.Games.Data;
using GameLens.Games.Models;
using Mediator;
using Microsoft.Azure.Cosmos;

namespace GameLens.Games.Features.UpdateGame;

public sealed class UpdateGameHandler(CosmosContainers containers) : ICommandHandler<UpdateGameCommand, Result<GameDto>>
{
    public async ValueTask<Result<GameDto>> Handle(UpdateGameCommand command, CancellationToken cancellationToken)
    {
        var game = new Game
        {
            Id = command.GameId,
            Title = command.Title.Trim(),
            Description = command.Description.Trim(),
            Year = command.Year,
            Genres = Normalizer.List(command.Genres),
            Platforms = Normalizer.List(command.Platforms),
            Developers = Normalizer.List(command.Developers),
            Publishers = Normalizer.List(command.Publishers)
        };

        var id = game.Id.ToString();

        try
        {
            await containers.Games.ReplaceItemAsync(
                game,
                id,
                new PartitionKey(id),
                cancellationToken: cancellationToken);
        }
        catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            return Result.NotFound("Game not found.");
        }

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
}
