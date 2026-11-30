using Desfecho;
using GameLens.Games.Features.GetGame;
using Shouldly;

namespace GameLens.Games.Tests.Functional.Features;

public sealed class GetGameTests(FunctionalTestFixture fixture) : FunctionalTestBase(fixture)
{
    [Fact]
    public async Task Send_ShouldReturnGame_WhenGameExists()
    {
        // Arrange
        var game = await CreateGameAsync();
        var query = new GetGameQuery(game.Id);

        // Act
        var result = await SendAsync(query);

        // Assert
        result.IsSuccess.ShouldBeTrue();

        result.Value.Id.ShouldBe(game.Id);
        result.Value.Title.ShouldBe(game.Title);
        result.Value.Description.ShouldBe(game.Description);
        result.Value.Year.ShouldBe(game.Year);
        result.Value.Genres.ShouldBe(game.Genres);
        result.Value.Platforms.ShouldBe(game.Platforms);
        result.Value.Developers.ShouldBe(game.Developers);
        result.Value.Publishers.ShouldBe(game.Publishers);
    }

    [Fact]
    public async Task Send_ShouldReturnNotFound_WhenGameDoesNotExist()
    {
        // Arrange
        var nonExistentGameId = Guid.CreateVersion7();
        var query = new GetGameQuery(nonExistentGameId);

        // Act
        var result = await SendAsync(query);

        // Assert
        result.IsError.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.NotFound);
    }

    [Fact]
    public async Task Send_ShouldReturnError_WhenQueryIsInvalid()
    {
        // Arrange
        var query = new GetGameQuery(Guid.Empty);

        // Act
        var result = await SendAsync(query);

        // Assert
        result.IsError.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.Validation);
    }
}
