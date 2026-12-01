using FluentValidation;

namespace GameLens.Games.Features.ListGames;

public sealed class ListGamesValidator : AbstractValidator<ListGamesQuery>
{
    public ListGamesValidator()
    {
        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);

        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(100)
            .When(x => x.Title is not null);
    }
}
