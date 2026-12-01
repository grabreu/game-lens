using GameLens.Games.Contracts;
using Microsoft.Azure.Cosmos;

namespace GameLens.Games.Features;

internal static class FullTextSearch
{
    private const int MaxTerms = 10;

    public const string Projection = "c.id, c.title, c.description, c.year, c.genres, c.platforms, c.developers, c.publishers";

    public static string[] Terms(string text) =>
        [.. text.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(MaxTerms)];

    public static string TermArguments(int count) =>
        string.Join(", ", Enumerable.Range(0, count).Select(index => $"@term{index}"));

    public static QueryDefinition WithTerms(this QueryDefinition definition, string[] terms)
    {
        for (var index = 0; index < terms.Length; index++)
        {
            definition = definition.WithParameter($"@term{index}", terms[index]);
        }

        return definition;
    }

    public static async Task<IReadOnlyList<GameDto>> ReadAsync(
        Container container,
        QueryDefinition definition,
        CancellationToken cancellationToken)
    {
        var games = new List<GameDto>();

        using var iterator = container.GetItemQueryIterator<Hit>(definition);

        while (iterator.HasMoreResults)
        {
            var page = await iterator.ReadNextAsync(cancellationToken);

            games.AddRange(page.Select(hit => new GameDto(
                hit.Id,
                hit.Title,
                hit.Description,
                hit.Year,
                hit.Genres,
                hit.Platforms,
                hit.Developers,
                hit.Publishers)));
        }

        return games;
    }

    private sealed record Hit(
        Guid Id,
        string Title,
        string Description,
        int Year,
        List<string> Genres,
        List<string> Platforms,
        List<string> Developers,
        List<string> Publishers);
}
