using Desfecho;
using GameLens.Games.Features.DeleteGame;
using GameLens.Games.Features.GetGame;
using Shouldly;

namespace GameLens.Games.Tests.Functional.Features;

public sealed class DeleteGameTests(FunctionalTestFixture fixture) : FunctionalTestBase(fixture)
{
    [Fact]
    public async Task Send_ShouldDeleteGame_WhenGameExists()
    {
        // Arrange
        var game = await CreateGameAsync();

        // Act
        var result = await SendAsync(new DeleteGameCommand(game.Id));

        // Assert
        result.IsSuccess.ShouldBeTrue();

        var lookup = await SendAsync(new GetGameQuery(game.Id));
        lookup.IsError.ShouldBeTrue();
        lookup.Error.Type.ShouldBe(ErrorType.NotFound);
    }

    [Fact]
    public async Task Send_ShouldReturnNotFound_WhenGameDoesNotExist()
    {
        // Arrange
        var command = new DeleteGameCommand(Guid.CreateVersion7());

        // Act
        var result = await SendAsync(command);

        // Assert
        result.IsError.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.NotFound);
    }

    [Fact]
    public async Task Send_ShouldReturnError_WhenCommandIsInvalid()
    {
        // Arrange
        var command = new DeleteGameCommand(Guid.Empty);

        // Act
        var result = await SendAsync(command);

        // Assert
        result.IsError.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.Validation);
    }
}
