using FluentValidation;

namespace GameLens.Games.Features.SearchGamesByFullText;

public sealed class SearchGamesByFullTextValidator : AbstractValidator<SearchGamesByFullTextQuery>
{
    public SearchGamesByFullTextValidator()
    {
        RuleFor(x => x.Text)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Top)
            .InclusiveBetween(1, 50);
    }
}
