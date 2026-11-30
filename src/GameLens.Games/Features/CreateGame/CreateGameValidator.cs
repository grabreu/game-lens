using FluentValidation;

namespace GameLens.Games.Features.CreateGame;

public sealed class CreateGameValidator : AbstractValidator<CreateGameCommand>
{
    public CreateGameValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(1000);

        RuleFor(x => x.Year)
            .InclusiveBetween(1950, DateTime.UtcNow.Year + 5);

        RuleFor(x => x.Genres)
            .NotEmpty();

        RuleForEach(x => x.Genres)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.Platforms)
            .NotEmpty();

        RuleForEach(x => x.Platforms)
            .NotEmpty()
            .MaximumLength(50);

        RuleForEach(x => x.Developers)
            .NotEmpty()
            .MaximumLength(50);

        RuleForEach(x => x.Publishers)
            .NotEmpty()
            .MaximumLength(50);
    }
}
