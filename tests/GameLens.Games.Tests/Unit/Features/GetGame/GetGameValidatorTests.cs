using FluentValidation.TestHelper;
using GameLens.Games.Features.GetGame;

namespace GameLens.Games.Tests.Unit.Features.GetGame;

public sealed class GetGameValidatorTests
{
    private readonly GetGameValidator _validator = new();
    private readonly GetGameQuery _validQuery = new(Guid.CreateVersion7());

    [Fact]
    public void Validate_ShouldHaveNoErrors_WhenQueryIsValid()
    {
        // Act
        var result = _validator.TestValidate(_validQuery);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenGameIdIsEmpty()
    {
        // Arrange
        var query = _validQuery with { GameId = Guid.Empty };

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.GameId);
    }
}
