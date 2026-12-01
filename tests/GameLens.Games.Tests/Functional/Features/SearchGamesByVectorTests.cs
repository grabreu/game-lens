using Desfecho;
using GameLens.Games.Features.SearchGamesByVector;
using Shouldly;

namespace GameLens.Games.Tests.Functional.Features;

public sealed class SearchGamesByVectorTests(FunctionalTestFixture fixture) : FunctionalTestBase(fixture)
{
    [Fact]
    public async Task Send_ShouldReturnMostSimilarGameFirst()
    {
        // Arrange
        var text = $"dark metroidvania {Guid.NewGuid():N}";
        var vector = FakeEmbeddingService.VectorFor(text);
        var similar = await CreateGameAsync(game => game.Embedding = vector);
        await CreateGameAsync(game => game.Embedding = [.. vector.Select(value => -value)]);

        // Act
        var result = await SendAsync(new SearchGamesByVectorQuery(text, 10));

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value[0].Game.Id.ShouldBe(similar.Id);
        result.Value[0].Score.ShouldBe(1, 0.001);
    }

    [Fact]
    public async Task Send_ShouldReturnAtMostTopGames()
    {
        // Arrange
        var vector = FakeEmbeddingService.VectorFor("dark metroidvania");
        await CreateGameAsync(game => game.Embedding = vector);
        await CreateGameAsync(game => game.Embedding = vector);

        // Act
        var result = await SendAsync(new SearchGamesByVectorQuery("dark metroidvania", 1));

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Count.ShouldBe(1);
    }

    [Fact]
    public async Task Send_ShouldReturnError_WhenQueryIsInvalid()
    {
        // Arrange
        var query = new SearchGamesByVectorQuery(string.Empty, 10);

        // Act
        var result = await SendAsync(query);

        // Assert
        result.IsError.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.Validation);
    }
}
