using Desfecho;
using GameLens.Games.Contracts;
using GameLens.Games.Data;
using Mediator;
using Microsoft.Azure.Cosmos;

namespace GameLens.Games.Features.SearchGamesByFullText;

public sealed class SearchGamesByFullTextHandler(CosmosContainers containers)
    : IQueryHandler<SearchGamesByFullTextQuery, Result<IReadOnlyList<GameDto>>>
{
    public async ValueTask<Result<IReadOnlyList<GameDto>>> Handle(
        SearchGamesByFullTextQuery query,
        CancellationToken cancellationToken)
    {
        var terms = FullTextSearch.Terms(query.Text);
        var arguments = FullTextSearch.TermArguments(terms.Length);

        var definition = new QueryDefinition(
            $"""
            SELECT TOP @top {FullTextSearch.Projection}
            FROM c
            ORDER BY RANK RRF(FullTextScore(c.title, {arguments}), FullTextScore(c.description, {arguments}))
            """)
            .WithParameter("@top", query.Top)
            .WithTerms(terms);

        return Result.Success(await FullTextSearch.ReadAsync(containers.Games, definition, cancellationToken));
    }
}
