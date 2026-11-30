using FluentValidation;

namespace GameLens.Games.Features.DeleteGame;

public sealed class DeleteGameValidator : AbstractValidator<DeleteGameCommand>
{
    public DeleteGameValidator()
    {
        RuleFor(x => x.GameId)
            .NotEmpty();
    }
}
