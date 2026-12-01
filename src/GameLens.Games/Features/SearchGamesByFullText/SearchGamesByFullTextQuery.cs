using Desfecho;
using GameLens.Games.Contracts;
using Mediator;

namespace GameLens.Games.Features.SearchGamesByFullText;

public sealed record SearchGamesByFullTextQuery(string Text, int Top)
    : IQuery<Result<IReadOnlyList<GameDto>>>;
