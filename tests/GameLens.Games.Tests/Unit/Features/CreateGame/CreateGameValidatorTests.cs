using FluentValidation.TestHelper;
using GameLens.Games.Features.CreateGame;

namespace GameLens.Games.Tests.Unit.Features.CreateGame;

public sealed class CreateGameValidatorTests
{
    private readonly CreateGameValidator _validator = new();
    private readonly CreateGameCommand _validCommand = new("Dark Souls 3");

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
}
