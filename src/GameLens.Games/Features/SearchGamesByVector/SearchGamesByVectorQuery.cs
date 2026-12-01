using Desfecho;
using GameLens.Games.Contracts;
using Mediator;

namespace GameLens.Games.Features.SearchGamesByVector;

public sealed record SearchGamesByVectorQuery(string Text, int Top)
    : IQuery<Result<IReadOnlyList<GameSearchResultDto>>>;
