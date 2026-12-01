using FluentValidation;

namespace GameLens.Games.Features.SearchGamesHybrid;

public sealed class SearchGamesHybridValidator : AbstractValidator<SearchGamesHybridQuery>
{
    public SearchGamesHybridValidator()
    {
        RuleFor(x => x.Text)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Top)
            .InclusiveBetween(1, 50);
    }
}
