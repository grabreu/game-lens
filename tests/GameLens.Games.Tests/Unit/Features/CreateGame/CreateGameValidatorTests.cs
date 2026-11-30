using FluentValidation.TestHelper;
using GameLens.Games.Features.CreateGame;

namespace GameLens.Games.Tests.Unit.Features.CreateGame;

public sealed class CreateGameValidatorTests
{
    private readonly CreateGameValidator _validator = new();

    private readonly CreateGameCommand _validCommand = new(
        "Dark Souls 3",
        "Challenging action RPG set in a decaying world.",
        ["action rpg", "soulslike"],
        ["pc", "ps4"],
        2016);

    [Fact]
    public void Validate_ShouldHaveNoErrors_WhenCommandIsValid()
    {
        // Act
        var result = _validator.TestValidate(_validCommand);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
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
    public void Validate_ShouldHaveError_WhenTitleExceedsMaximumLength()
    {
        // Arrange
        var command = _validCommand with { Title = new('a', 201) };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenDescriptionIsEmpty()
    {
        // Arrange
        var command = _validCommand with { Description = string.Empty };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Description);
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenDescriptionExceedsMaximumLength()
    {
        // Arrange
        var command = _validCommand with { Description = new('a', 1001) };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Description);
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
    public void Validate_ShouldHaveError_WhenGenreIsEmpty()
    {
        // Arrange
        var command = _validCommand with { Genres = ["soulslike", string.Empty] };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor("Genres[1]");
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenGenreExceedsMaximumLength()
    {
        // Arrange
        var command = _validCommand with { Genres = [new('a', 51)] };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor("Genres[0]");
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

    [Fact]
    public void Validate_ShouldHaveError_WhenPlatformIsEmpty()
    {
        // Arrange
        var command = _validCommand with { Platforms = ["pc", string.Empty] };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor("Platforms[1]");
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenPlatformExceedsMaximumLength()
    {
        // Arrange
        var command = _validCommand with { Platforms = [new('a', 51)] };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor("Platforms[0]");
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenYearIsNotProvided()
    {
        // Arrange
        var command = _validCommand with { Year = 0 };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Year);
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
    public void Validate_ShouldHaveError_WhenYearIsTooFarInTheFuture()
    {
        // Arrange
        var command = _validCommand with { Year = DateTime.UtcNow.Year + 6 };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Year);
    }
}
