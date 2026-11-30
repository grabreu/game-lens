using FluentValidation.TestHelper;
using GameLens.Games.Features.UpdateGame;

namespace GameLens.Games.Tests.Unit.Features.UpdateGame;

public sealed class UpdateGameValidatorTests
{
    private readonly UpdateGameValidator _validator = new();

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
    public void Validate_ShouldHaveNoErrors_WhenCommandIsValid()
    {
        // Act
        var result = _validator.TestValidate(_validCommand);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenGameIdIsEmpty()
    {
        // Arrange
        var command = _validCommand with { GameId = Guid.Empty };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.GameId);
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenTitleIsEmpty()
    {
        // Arrange
        var command = _validCommand with { Title = string.Empty };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenYearIsBeforeMinimum()
    {
        // Arrange
        var command = _validCommand with { Year = 1949 };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Year);
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenGenresIsEmpty()
    {
        // Arrange
        var command = _validCommand with { Genres = [] };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Genres);
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenPlatformsIsEmpty()
    {
        // Arrange
        var command = _validCommand with { Platforms = [] };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Platforms);
    }
}
