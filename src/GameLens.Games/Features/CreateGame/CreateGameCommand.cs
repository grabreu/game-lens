using Desfecho;
using GameLens.Games.Contracts;
using Mediator;

namespace GameLens.Games.Features.CreateGame;

public sealed record CreateGameCommand(
    string Title,
    string Description,
    int Year,
    IReadOnlyList<string> Genres,
    IReadOnlyList<string> Platforms,
    IReadOnlyList<string>? Developers = null,
    IReadOnlyList<string>? Publishers = null) : ICommand<Result<GameDto>>;
