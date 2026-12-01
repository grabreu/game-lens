using FluentValidation.TestHelper;
using GameLens.Games.Features.SearchGamesHybrid;

namespace GameLens.Games.Tests.Unit.Features.SearchGamesHybrid;

public sealed class SearchGamesHybridValidatorTests
{
    private readonly SearchGamesHybridValidator _validator = new();
    private readonly SearchGamesHybridQuery _validQuery = new("dark metroidvania", 10);

    [Fact]
    public void Validate_ShouldHaveNoErrors_WhenQueryIsValid()
    {
        // Act
        var result = _validator.TestValidate(_validQuery);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenTextIsEmpty()
    {
        // Arrange
        var query = _validQuery with { Text = string.Empty };

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Text);
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenTextExceedsMaximumLength()
    {
        // Arrange
        var query = _validQuery with { Text = new string('a', 201) };

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Text);
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenTopIsBelowMinimum()
    {
        // Arrange
        var query = _validQuery with { Top = 0 };

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Top);
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenTopExceedsMaximum()
    {
        // Arrange
        var query = _validQuery with { Top = 51 };

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Top);
    }
}
