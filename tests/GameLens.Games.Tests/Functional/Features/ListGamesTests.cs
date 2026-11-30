using Desfecho;
using GameLens.Games.Contracts;
using GameLens.Games.Features.ListGames;
using Shouldly;

namespace GameLens.Games.Tests.Functional.Features;

public sealed class ListGamesTests(FunctionalTestFixture fixture) : FunctionalTestBase(fixture)
{
    [Fact]
    public async Task Send_ShouldReturnFullPageWithToken_WhenMoreGamesExist()
    {
        // Arrange
        await CreateGameAsync();
        await CreateGameAsync();
        await CreateGameAsync();

        // Act
        var result = await SendAsync(new ListGamesQuery(2, null));

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Items.Count.ShouldBe(2);
        result.Value.ContinuationToken.ShouldNotBeNull();
    }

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
    public async Task Send_ShouldReturnError_WhenQueryIsInvalid()
    {
        // Arrange
        var query = new ListGamesQuery(0, null);

        // Act
        var result = await SendAsync(query);

        // Assert
        result.IsError.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.Validation);
    }

    [Fact]
    public async Task Send_ShouldReturnError_WhenContinuationTokenIsInvalid()
    {
        // Arrange
        var query = new ListGamesQuery(2, "not-a-valid-token");

        // Act
        var result = await SendAsync(query);

        // Assert
        result.IsError.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.Validation);
    }

    private async Task<List<GameDto>> ListAllAsync(int pageSize)
    {
        var games = new List<GameDto>();
        string? token = null;

        do
        {
            var result = await SendAsync(new ListGamesQuery(pageSize, token));
            result.IsSuccess.ShouldBeTrue();

            games.AddRange(result.Value.Items);
            token = result.Value.ContinuationToken;
        }
        while (token is not null);

        return games;
    }
}
