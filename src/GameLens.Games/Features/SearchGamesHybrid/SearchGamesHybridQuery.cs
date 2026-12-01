using Desfecho;
using GameLens.Games.Contracts;
using Mediator;

namespace GameLens.Games.Features.SearchGamesHybrid;

public sealed record SearchGamesHybridQuery(string Text, int Top)
    : IQuery<Result<IReadOnlyList<GameDto>>>;
