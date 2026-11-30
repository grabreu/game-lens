using Desfecho;
using GameLens.Games.Contracts;
using Mediator;

namespace GameLens.Games.Features.CreateGame;

public sealed record CreateGameCommand(
    string Title,
    string Description,
    IReadOnlyList<string> Genres,
    IReadOnlyList<string> Platforms,
    int Year) : ICommand<Result<GameDto>>;
