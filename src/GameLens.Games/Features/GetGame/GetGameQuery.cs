using Desfecho;
using GameLens.Games.Contracts;
using Mediator;

namespace GameLens.Games.Features.GetGame;

public sealed record GetGameQuery(Guid GameId) : IQuery<Result<GameDto>>;
