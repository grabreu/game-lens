using FluentValidation;

namespace GameLens.Games.Features.SearchGamesByVector;

public sealed class SearchGamesByVectorValidator : AbstractValidator<SearchGamesByVectorQuery>
{
    public SearchGamesByVectorValidator()
    {
        RuleFor(x => x.Text)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Top)
            .InclusiveBetween(1, 50);
    }
}
