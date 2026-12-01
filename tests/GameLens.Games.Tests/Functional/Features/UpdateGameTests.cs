using Desfecho;
using GameLens.Games.Features.UpdateGame;
using Shouldly;

namespace GameLens.Games.Tests.Functional.Features;

public sealed class UpdateGameTests(FunctionalTestFixture fixture) : FunctionalTestBase(fixture)
{
    private readonly UpdateGameCommand _validCommand = new(
        Guid.CreateVersion7(),
        "Dark Souls 3",
        "Challenging action RPG set in a decaying world.",
        2016,
        ["action rpg", "soulslike"],
        ["pc", "ps4"],
        ["fromsoftware"],
        ["bandai namco"]);

    [Fact]
    public async Task Send_ShouldReplaceGame_WhenGameExists()
    {
        // Arrange
        var game = await CreateGameAsync();
        var command = _validCommand with { GameId = game.Id };

        // Act
        var result = await SendAsync(command);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Id.ShouldBe(game.Id);

        var savedGame = await GetSavedGameAsync(game.Id);
        savedGame.Title.ShouldBe(command.Title);
        savedGame.Description.ShouldBe(command.Description);
        savedGame.Year.ShouldBe(command.Year);
        savedGame.Genres.ShouldBe(command.Genres);
        savedGame.Platforms.ShouldBe(command.Platforms);
        savedGame.Developers.ShouldBe(command.Developers);
        savedGame.Publishers.ShouldBe(command.Publishers);
        savedGame.Embedding.Length.ShouldBe(FakeEmbeddingService.Dimensions);
    }

    [Fact]
    public async Task Send_ShouldNormalizeGame_WhenCommandHasExtraWhitespaceCasingOrDuplicates()
    {
        // Arrange
        var game = await CreateGameAsync();
        var command = _validCommand with
        {
            GameId = game.Id,
            Title = "  Dark Souls 3  ",
            Description = "  Challenging action RPG.  ",
            Genres = [" Action RPG ", "action rpg", "Soulslike"],
            Platforms = ["PC", " pc ", "PS4"],
            Developers = [" FromSoftware ", "fromsoftware"],
            Publishers = ["Bandai Namco", " bandai namco ", "Sony"]
        };

        // Act
        var result = await SendAsync(command);

        // Assert
        result.IsSuccess.ShouldBeTrue();

        var savedGame = await GetSavedGameAsync(game.Id);
        savedGame.Title.ShouldBe("Dark Souls 3");
        savedGame.Description.ShouldBe("Challenging action RPG.");
        savedGame.Genres.ShouldBe(["action rpg", "soulslike"]);
        savedGame.Platforms.ShouldBe(["pc", "ps4"]);
        savedGame.Developers.ShouldBe(["fromsoftware"]);
        savedGame.Publishers.ShouldBe(["bandai namco", "sony"]);
    }

    [Fact]
    public async Task Send_ShouldClearDevelopersAndPublishers_WhenNotProvided()
    {
        // Arrange
        var game = await CreateGameAsync();
        var command = _validCommand with { GameId = game.Id, Developers = null, Publishers = null };

        // Act
        var result = await SendAsync(command);

        // Assert
        result.IsSuccess.ShouldBeTrue();

        var savedGame = await GetSavedGameAsync(game.Id);
        savedGame.Developers.ShouldBeEmpty();
        savedGame.Publishers.ShouldBeEmpty();
    }

    [Fact]
    public async Task Send_ShouldReturnNotFound_WhenGameDoesNotExist()
    {
        // Arrange
        var command = _validCommand with { GameId = Guid.CreateVersion7() };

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
        var game = await CreateGameAsync();
        var command = _validCommand with { GameId = game.Id, Title = string.Empty };

        // Act
        var result = await SendAsync(command);

        // Assert
        result.IsError.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.Validation);
    }
}
