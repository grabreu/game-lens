using Desfecho;
using GameLens.Embeddings.Contracts;
using GameLens.Games.Contracts;
using GameLens.Games.Data;
using Mediator;
using Microsoft.Azure.Cosmos;

namespace GameLens.Games.Features.SearchGamesByVector;

public sealed class SearchGamesByVectorHandler(CosmosContainers containers, IEmbeddingService embeddings)
    : IQueryHandler<SearchGamesByVectorQuery, Result<IReadOnlyList<GameSearchResultDto>>>
{
    public async ValueTask<Result<IReadOnlyList<GameSearchResultDto>>> Handle(
        SearchGamesByVectorQuery query,
        CancellationToken cancellationToken)
    {
        var embedding = await embeddings.EmbedAsync(query.Text.Trim(), cancellationToken);

        var definition = new QueryDefinition(
            """
            SELECT TOP @top c.id, c.title, c.description, c.year, c.genres, c.platforms, c.developers, c.publishers,
                VectorDistance(c.embedding, @embedding) AS score
            FROM c
            ORDER BY VectorDistance(c.embedding, @embedding)
            """)
            .WithParameter("@top", query.Top)
            .WithParameter("@embedding", embedding);

        var results = new List<GameSearchResultDto>();

        using var iterator = containers.Games.GetItemQueryIterator<Hit>(definition);

        while (iterator.HasMoreResults)
        {
            var page = await iterator.ReadNextAsync(cancellationToken);

            results.AddRange(page.Select(hit => new GameSearchResultDto(
                new GameDto(
                    hit.Id,
                    hit.Title,
                    hit.Description,
                    hit.Year,
                    hit.Genres,
                    hit.Platforms,
                    hit.Developers,
                    hit.Publishers),
                hit.Score)));
        }

        return results;
    }

    private sealed record Hit(
        Guid Id,
        string Title,
        string Description,
        int Year,
        List<string> Genres,
        List<string> Platforms,
        List<string> Developers,
        List<string> Publishers,
        double Score);
}
