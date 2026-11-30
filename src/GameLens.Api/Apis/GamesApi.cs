using Desfecho;
using GameLens.Games.Contracts;
using GameLens.Games.Features.CreateGame;
using GameLens.Games.Features.GetGame;
using Mediator;

namespace GameLens.Api.Apis;

public static class GamesApi
{
    public static IEndpointRouteBuilder MapGamesApi(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/games")
            .WithTags("Games");

        group.MapPost("/", CreateGame)
            .WithName("CreateGame")
            .WithSummary("Create Game")
            .WithDescription("Creates a new game in the catalog.")
            .Produces<GameDto>(StatusCodes.Status201Created)
            .ProducesValidationProblem();

        group.MapGet("/{gameId:guid}", GetGame)
            .WithName("GetGame")
            .WithSummary("Get Game")
            .WithDescription("Retrieves a game by its unique identifier.")
            .Produces<GameDto>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .Produces(StatusCodes.Status404NotFound);

        return app;
    }

    private static ValueTask<IResult> CreateGame(
        CreateGameRequest request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new CreateGameCommand(
            request.Title,
            request.Description,
            request.Year,
            request.Genres,
            request.Platforms,
            request.Developers,
            request.Publishers);

        return sender.Send(command, cancellationToken)
            .ToCreated(game => $"/games/{game.Id}");
    }

    private static ValueTask<IResult> GetGame(Guid gameId, ISender sender, CancellationToken cancellationToken)
    {
        return sender.Send(new GetGameQuery(gameId), cancellationToken).ToOk();
    }
}

public record CreateGameRequest(
    string Title,
    string Description,
    int Year,
    IReadOnlyList<string> Genres,
    IReadOnlyList<string> Platforms,
    IReadOnlyList<string>? Developers = null,
    IReadOnlyList<string>? Publishers = null);
