using FluentValidation.TestHelper;
using GameLens.Games.Features.DeleteGame;

namespace GameLens.Games.Tests.Unit.Features.DeleteGame;

public sealed class DeleteGameValidatorTests
{
    private readonly DeleteGameValidator _validator = new();
    private readonly DeleteGameCommand _validCommand = new(Guid.CreateVersion7());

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
}
