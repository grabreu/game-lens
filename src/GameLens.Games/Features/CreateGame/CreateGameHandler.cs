using Desfecho;
using GameLens.Games.Contracts;
using GameLens.Games.Data;
using GameLens.Games.Models;
using Mediator;
using Microsoft.Azure.Cosmos;

namespace GameLens.Games.Features.CreateGame;

public sealed class CreateGameHandler(CosmosContainers containers) : ICommandHandler<CreateGameCommand, Result<GameDto>>
{
    public async ValueTask<Result<GameDto>> Handle(CreateGameCommand command, CancellationToken cancellationToken)
    {
        var game = new Game
        {
            Id = Guid.CreateVersion7(),
            Title = command.Title
        };

        await containers.Games.CreateItemAsync(
            game,
            new PartitionKey(game.Id.ToString()),
            cancellationToken: cancellationToken);

        return new GameDto(game.Id, game.Title);
    }
}
