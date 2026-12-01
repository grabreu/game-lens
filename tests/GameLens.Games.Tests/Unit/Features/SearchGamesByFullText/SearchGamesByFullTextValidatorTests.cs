using FluentValidation.TestHelper;
using GameLens.Games.Features.SearchGamesByFullText;

namespace GameLens.Games.Tests.Unit.Features.SearchGamesByFullText;

public sealed class SearchGamesByFullTextValidatorTests
{
    private readonly SearchGamesByFullTextValidator _validator = new();
    private readonly SearchGamesByFullTextQuery _validQuery = new("dark metroidvania", 10);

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
