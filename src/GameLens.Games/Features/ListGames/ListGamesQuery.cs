using Desfecho;
using GameLens.Games.Contracts;
using Mediator;

namespace GameLens.Games.Features.ListGames;

public sealed record ListGamesQuery(int PageSize, string? Title, string? ContinuationToken)
    : IQuery<Result<GamesPageDto>>;
