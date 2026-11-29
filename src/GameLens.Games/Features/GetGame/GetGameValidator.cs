using FluentValidation;

namespace GameLens.Games.Features.GetGame;

public sealed class GetGameValidator : AbstractValidator<GetGameQuery>
{
    public GetGameValidator()
    {
        RuleFor(x => x.GameId)
            .NotEmpty();
    }
}
