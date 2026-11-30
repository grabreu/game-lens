using GameLens.Games.Data;
using GameLens.Games.Features.ListGames;
using GameLens.Games.Models;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace GameLens.Games.Tests.Functional.Features;

// TEMPORARY: reports how the emulator pages ORDER BY queries. Remove after reading the CI log.
public sealed class TmpCiDiagnosticTests(FunctionalTestFixture fixture) : FunctionalTestBase(fixture)
{
    [Fact]
    public async Task Diagnostic()
    {
        var ct = TestContext.Current.CancellationToken;
        var games = fixture.Services.GetRequiredService<CosmosContainers>().Games;

        await CreateGameAsync();
        await CreateGameAsync();
        await CreateGameAsync();

        var feedRanges = (await games.GetFeedRangesAsync(ct)).Count;
        var handler = (await SendAsync(new ListGamesQuery(2, null))).Value.Items.Count;
        var orderByTitle = await PageSizeAsync(games, "SELECT * FROM c ORDER BY c.title", ct);
        var orderByTitleAndId = await PageSizeAsync(games, "SELECT * FROM c ORDER BY c.title, c.id", ct);
        var noOrder = await PageSizeAsync(games, "SELECT * FROM c", ct);
        var total = (await games.GetItemQueryIterator<Game>("SELECT * FROM c").ReadNextAsync(ct)).Count;

        true.ShouldBeFalse(
            $"DIAGNOSTIC feedRanges={feedRanges} handler={handler} orderByTitle={orderByTitle} " +
            $"orderByTitleAndId={orderByTitleAndId} noOrder={noOrder} firstPageOfAll={total}");
    }

    private static async Task<int> PageSizeAsync(Container games, string sql, CancellationToken ct)
    {
        using var iterator = games.GetItemQueryIterator<Game>(
            new QueryDefinition(sql),
            null,
            new QueryRequestOptions { MaxItemCount = 2 });

        return (await iterator.ReadNextAsync(ct)).Count;
    }
}
