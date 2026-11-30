using Desfecho;
using GameLens.Games.Contracts;
using Mediator;

namespace GameLens.Games.Features.UpdateGame;

public sealed record UpdateGameCommand(
    Guid GameId,
    string Title,
    string Description,
    int Year,
    IReadOnlyList<string> Genres,
    IReadOnlyList<string> Platforms,
    IReadOnlyList<string>? Developers = null,
    IReadOnlyList<string>? Publishers = null) : ICommand<Result<GameDto>>;
