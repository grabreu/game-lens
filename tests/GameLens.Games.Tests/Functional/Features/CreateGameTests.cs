using Desfecho;
using GameLens.Games.Features.CreateGame;
using Shouldly;

namespace GameLens.Games.Tests.Functional.Features;

public sealed class CreateGameTests(FunctionalTestFixture fixture) : FunctionalTestBase(fixture)
{
    private readonly CreateGameCommand _validCommand = new(
        "Dark Souls 3",
        "Challenging action RPG set in a decaying world.",
        ["action rpg", "soulslike"],
        ["pc", "ps4"],
        2016);

    [Fact]
    public async Task Send_ShouldSaveGame_WhenCommandIsValid()
    {
        // Arrange
        var command = _validCommand;

        // Act
        var result = await SendAsync(command);

        // Assert
        result.IsSuccess.ShouldBeTrue();

        var savedGame = await GetSavedGameAsync(result.Value.Id);
        savedGame.Title.ShouldBe(command.Title);
        savedGame.Description.ShouldBe(command.Description);
        savedGame.Genres.ShouldBe(command.Genres);
        savedGame.Platforms.ShouldBe(command.Platforms);
        savedGame.Year.ShouldBe(command.Year);
    }

    [Fact]
    public async Task Send_ShouldNormalizeGame_WhenCommandHasExtraWhitespaceCasingOrDuplicates()
    {
        // Arrange
        var command = _validCommand with
        {
            Title = "  Dark Souls 3  ",
            Description = "  Challenging action RPG.  ",
            Genres = [" Action RPG ", "action rpg", "Soulslike"],
            Platforms = ["PC", " pc ", "PS4"]
        };

        // Act
        var result = await SendAsync(command);

        // Assert
        result.IsSuccess.ShouldBeTrue();

        var savedGame = await GetSavedGameAsync(result.Value.Id);
        savedGame.Title.ShouldBe("Dark Souls 3");
        savedGame.Description.ShouldBe("Challenging action RPG.");
        savedGame.Genres.ShouldBe(["action rpg", "soulslike"]);
        savedGame.Platforms.ShouldBe(["pc", "ps4"]);
    }

    [Fact]
    public async Task Send_ShouldReturnError_WhenCommandIsInvalid()
    {
        // Arrange
        var command = _validCommand with { Title = string.Empty };

        // Act
        var result = await SendAsync(command);

        // Assert
        result.IsError.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.Validation);
    }
}
