using Desfecho;
using GameLens.Embeddings.Contracts;
using GameLens.Games.Contracts;
using GameLens.Games.Data;
using Mediator;
using Microsoft.Azure.Cosmos;

namespace GameLens.Games.Features.SearchGamesHybrid;

public sealed class SearchGamesHybridHandler(CosmosContainers containers, IEmbeddingService embeddings)
    : IQueryHandler<SearchGamesHybridQuery, Result<IReadOnlyList<GameDto>>>
{
    public async ValueTask<Result<IReadOnlyList<GameDto>>> Handle(
        SearchGamesHybridQuery query,
        CancellationToken cancellationToken)
    {
        var text = query.Text.Trim();
        var embedding = await embeddings.EmbedAsync(text, cancellationToken);
        var terms = FullTextSearch.Terms(text);
        var arguments = FullTextSearch.TermArguments(terms.Length);

        var definition = new QueryDefinition(
            $"""
            SELECT TOP @top {FullTextSearch.Projection}
            FROM c
            ORDER BY RANK RRF(
                FullTextScore(c.title, {arguments}),
                FullTextScore(c.description, {arguments}),
                VectorDistance(c.embedding, @embedding))
            """)
            .WithParameter("@top", query.Top)
            .WithParameter("@embedding", embedding)
            .WithTerms(terms);

        return Result.Success(await FullTextSearch.ReadAsync(containers.Games, definition, cancellationToken));
    }
}
