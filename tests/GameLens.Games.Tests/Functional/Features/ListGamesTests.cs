using Desfecho;
using GameLens.Games.Contracts;
using GameLens.Games.Features.ListGames;
using Shouldly;

namespace GameLens.Games.Tests.Functional.Features;

public sealed class ListGamesTests(FunctionalTestFixture fixture) : FunctionalTestBase(fixture)
{
    [Fact]
    public async Task Send_ShouldReturnEveryGameOnce_WhenFollowingContinuationTokens()
    {
        // Arrange
        var created = new[] { await CreateGameAsync(), await CreateGameAsync(), await CreateGameAsync() };

        // Act
        var games = await ListAllAsync(2);

        // Assert
        var ids = games.Select(game => game.Id).ToList();
        ids.ShouldBeUnique();
        created.Select(game => game.Id).ShouldBeSubsetOf(ids);
    }

    [Fact]
    public async Task Send_ShouldReturnGamesOrderedByTitle()
    {
        // Arrange
        await CreateGameAsync(game => game.Title = "Zelda");
        await CreateGameAsync(game => game.Title = "Alan Wake");
        await CreateGameAsync(game => game.Title = "Metroid");

        // Act
        var games = await ListAllAsync(2);

        // Assert
        var titles = games.Select(game => game.Title).ToList();
        titles.ShouldBe(titles.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Send_ShouldReturnOnlyMatchingGames_WhenTitleIsGivenIgnoringCase()
    {
        // Arrange
        var marker = Guid.NewGuid().ToString("N");
        var first = await CreateGameAsync(game => game.Title = $"Dark {marker} Souls");
        var second = await CreateGameAsync(game => game.Title = $"{marker.ToUpperInvariant()} Quest");
        await CreateGameAsync(game => game.Title = "Unrelated Game");

        // Act
        var games = await ListAllAsync(1, marker.ToUpperInvariant());

        // Assert
        games.Select(game => game.Id).ShouldBe([first.Id, second.Id], ignoreOrder: true);
    }

    [Fact]
    public async Task Send_ShouldReturnEmptyPage_WhenNoTitleMatches()
    {
        // Arrange
        var query = new ListGamesQuery(20, Guid.NewGuid().ToString("N"), null);

        // Act
        var result = await SendAsync(query);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Items.ShouldBeEmpty();
        result.Value.ContinuationToken.ShouldBeNull();
    }

    [Fact]
    public async Task Send_ShouldReturnError_WhenTitleIsBlank()
    {
        // Arrange
        var query = new ListGamesQuery(20, "  ", null);

        // Act
        var result = await SendAsync(query);

        // Assert
        result.IsError.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.Validation);
    }

    [Fact]
    public async Task Send_ShouldReturnError_WhenQueryIsInvalid()
    {
        // Arrange
        var query = new ListGamesQuery(0, null, null);

        // Act
        var result = await SendAsync(query);

        // Assert
        result.IsError.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.Validation);
    }

    private async Task<List<GameDto>> ListAllAsync(int pageSize, string? title = null)
    {
        var games = new List<GameDto>();
        string? token = null;

        do
        {
            var result = await SendAsync(new ListGamesQuery(pageSize, title, token));
            result.IsSuccess.ShouldBeTrue();

            games.AddRange(result.Value.Items);
            token = result.Value.ContinuationToken;
        }
        while (token is not null);

        return games;
    }
}
