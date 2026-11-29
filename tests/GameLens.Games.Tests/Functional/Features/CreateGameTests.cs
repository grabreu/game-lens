using Desfecho;
using GameLens.Games.Features.CreateGame;
using Shouldly;

namespace GameLens.Games.Tests.Functional.Features;

public sealed class CreateGameTests(FunctionalTestFixture fixture) : FunctionalTestBase(fixture)
{
    [Fact]
    public async Task Send_ShouldSaveGame_WhenCommandIsValid()
    {
        // Arrange
        var command = new CreateGameCommand("Dark Souls 3");

        // Act
        var result = await SendAsync(command);

        // Assert
        result.IsSuccess.ShouldBeTrue();

        var savedGame = await GetSavedGameAsync(result.Value.Id);
        savedGame.Title.ShouldBe(command.Title);
    }

    [Fact]
    public async Task Send_ShouldReturnError_WhenCommandIsInvalid()
    {
        // Arrange
        var command = new CreateGameCommand(string.Empty);

        // Act
        var result = await SendAsync(command);

        // Assert
        result.IsError.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.Validation);
    }
}
