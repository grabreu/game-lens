using Desfecho;
using GameLens.Games.Contracts;
using Mediator;

namespace GameLens.Games.Features.CreateGame;

public sealed record CreateGameCommand(string Title) : ICommand<Result<GameDto>>;
