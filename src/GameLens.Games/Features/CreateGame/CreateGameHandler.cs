using Desfecho;
using GameLens.Embeddings.Contracts;
using GameLens.Games.Contracts;
using GameLens.Games.Data;
using GameLens.Games.Models;
using Mediator;
using Microsoft.Azure.Cosmos;

namespace GameLens.Games.Features.CreateGame;

public sealed class CreateGameHandler(CosmosContainers containers, IEmbeddingService embeddings)
    : ICommandHandler<CreateGameCommand, Result<GameDto>>
{
    public async ValueTask<Result<GameDto>> Handle(CreateGameCommand command, CancellationToken cancellationToken)
    {
        var game = new Game
        {
            Id = Guid.CreateVersion7(),
            Title = command.Title.Trim(),
            Description = command.Description.Trim(),
            Year = command.Year,
            Genres = Normalizer.List(command.Genres),
            Platforms = Normalizer.List(command.Platforms),
            Developers = Normalizer.List(command.Developers),
            Publishers = Normalizer.List(command.Publishers)
        };

        game.Embedding = await embeddings.EmbedAsync(GameEmbeddingText.From(game), cancellationToken);

        await containers.Games.CreateItemAsync(
            game,
            new PartitionKey(game.Id.ToString()),
            cancellationToken: cancellationToken);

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
