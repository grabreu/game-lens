using System.Net;
using Desfecho;
using GameLens.Games.Data;
using GameLens.Games.Models;
using Mediator;
using Microsoft.Azure.Cosmos;

namespace GameLens.Games.Features.DeleteGame;

public sealed class DeleteGameHandler(CosmosContainers containers) : ICommandHandler<DeleteGameCommand, Result>
{
    public async ValueTask<Result> Handle(DeleteGameCommand command, CancellationToken cancellationToken)
    {
        var id = command.GameId.ToString();

        try
        {
            await containers.Games.DeleteItemAsync<Game>(
                id,
                new PartitionKey(id),
                cancellationToken: cancellationToken);

            return Result.Success();
        }
        catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            return Result.NotFound("Game not found.");
        }
    }
}
