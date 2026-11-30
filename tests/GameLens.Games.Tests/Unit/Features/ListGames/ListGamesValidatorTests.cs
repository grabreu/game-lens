using FluentValidation.TestHelper;
using GameLens.Games.Features.ListGames;

namespace GameLens.Games.Tests.Unit.Features.ListGames;

public sealed class ListGamesValidatorTests
{
    private readonly ListGamesValidator _validator = new();
    private readonly ListGamesQuery _validQuery = new(20, null);

    [Fact]
    public void Validate_ShouldHaveNoErrors_WhenQueryIsValid()
    {
        // Act
        var result = _validator.TestValidate(_validQuery);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenPageSizeIsBelowMinimum()
    {
        // Arrange
        var query = _validQuery with { PageSize = 0 };

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.PageSize);
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenPageSizeExceedsMaximum()
    {
        // Arrange
        var query = _validQuery with { PageSize = 101 };

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.PageSize);
    }
}
