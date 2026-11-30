using Desfecho;
using Mediator;

namespace GameLens.Games.Features.DeleteGame;

public sealed record DeleteGameCommand(Guid GameId) : ICommand<Result>;
