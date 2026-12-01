using System.Net;
using Desfecho;
using GameLens.Api.Cursors;
using GameLens.Games.Contracts;
using GameLens.Games.Features.CreateGame;
using GameLens.Games.Features.DeleteGame;
using GameLens.Games.Features.GetGame;
using GameLens.Games.Features.ListGames;
using GameLens.Games.Features.SearchGamesByFullText;
using GameLens.Games.Features.SearchGamesByVector;
using GameLens.Games.Features.SearchGamesHybrid;
using GameLens.Games.Features.UpdateGame;
using Mediator;
using Microsoft.Azure.Cosmos;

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

        group.MapPut("/{gameId:guid}", UpdateGame)
            .WithName("UpdateGame")
            .WithSummary("Update Game")
            .WithDescription("Replaces all the details of an existing game.")
            .Produces<GameDto>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .Produces(StatusCodes.Status404NotFound);

        group.MapDelete("/{gameId:guid}", DeleteGame)
            .WithName("DeleteGame")
            .WithSummary("Delete Game")
            .WithDescription("Deletes a game from the catalog by its unique identifier.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .Produces(StatusCodes.Status404NotFound);

        group.MapGet("/", ListGames)
            .WithName("ListGames")
            .WithSummary("List Games")
            .WithDescription(
                "Lists games ordered by title, one page at a time. " +
                "Pass title to keep only games whose title contains it, ignoring case. " +
                "Pass the returned nextCursor as cursor to get the next page; a null nextCursor means the last page.")
            .Produces<GamesPageResponse>(StatusCodes.Status200OK)
            .ProducesValidationProblem();

        group.MapGet("/search/vector", SearchGamesByVector)
            .WithName("SearchGamesByVector")
            .WithSummary("Search Games By Meaning")
            .WithDescription(
                "Finds the games closest in meaning to the text, best match first, using vector search. " +
                "Top is the number of games to return (1 to 50, default 10); score is the cosine similarity.")
            .Produces<IReadOnlyList<GameSearchResultDto>>(StatusCodes.Status200OK)
            .ProducesValidationProblem();

        group.MapGet("/search/fulltext", SearchGamesByFullText)
            .WithName("SearchGamesByFullText")
            .WithSummary("Search Games By Keywords")
            .WithDescription(
                "Finds the games whose title or description best match the words of the text, best match first, " +
                "using full-text search (BM25). Top is the number of games to return (1 to 50, default 10).")
            .Produces<IReadOnlyList<GameDto>>(StatusCodes.Status200OK)
            .ProducesValidationProblem();

        group.MapGet("/search/hybrid", SearchGamesHybrid)
            .WithName("SearchGamesHybrid")
            .WithSummary("Search Games By Keywords And Meaning")
            .WithDescription(
                "Combines full-text and vector search with Reciprocal Rank Fusion, best match first. " +
                "Top is the number of games to return (1 to 50, default 10).")
            .Produces<IReadOnlyList<GameDto>>(StatusCodes.Status200OK)
            .ProducesValidationProblem();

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

    private static async ValueTask<IResult> ListGames(
        ISender sender,
        CancellationToken cancellationToken,
        int pageSize = 20,
        string? title = null,
        string? cursor = null)
    {
        if (!CursorCodec.TryDecode(cursor, out var token))
        {
            return InvalidCursor();
        }

        try
        {
            var result = await sender.Send(new ListGamesQuery(pageSize, title, token), cancellationToken);

            return result.Map(page => new GamesPageResponse(
                page.Items,
                page.ContinuationToken is { } nextToken
                    ? CursorCodec.Encode(nextToken)
                    : null))
                .ToOk();
        }
        catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.BadRequest && token is not null)
        {
            return InvalidCursor();
        }
    }

    private static ValueTask<IResult> SearchGamesByVector(
        ISender sender,
        CancellationToken cancellationToken,
        string? q = null,
        int top = 10)
    {
        return sender.Send(new SearchGamesByVectorQuery(q ?? string.Empty, top), cancellationToken).ToOk();
    }

    private static ValueTask<IResult> SearchGamesByFullText(
        ISender sender,
        CancellationToken cancellationToken,
        string? q = null,
        int top = 10)
    {
        return sender.Send(new SearchGamesByFullTextQuery(q ?? string.Empty, top), cancellationToken).ToOk();
    }

    private static ValueTask<IResult> SearchGamesHybrid(
        ISender sender,
        CancellationToken cancellationToken,
        string? q = null,
        int top = 10)
    {
        return sender.Send(new SearchGamesHybridQuery(q ?? string.Empty, top), cancellationToken).ToOk();
    }

    private static ValueTask<IResult> UpdateGame(
        Guid gameId,
        UpdateGameRequest request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new UpdateGameCommand(
            gameId,
            request.Title,
            request.Description,
            request.Year,
            request.Genres,
            request.Platforms,
            request.Developers,
            request.Publishers);

        return sender.Send(command, cancellationToken).ToOk();
    }

    private static ValueTask<IResult> DeleteGame(Guid gameId, ISender sender, CancellationToken cancellationToken)
    {
        return sender.Send(new DeleteGameCommand(gameId), cancellationToken).ToNoContent();
    }

    private static ValueTask<IResult> GetGame(Guid gameId, ISender sender, CancellationToken cancellationToken)
    {
        return sender.Send(new GetGameQuery(gameId), cancellationToken).ToOk();
    }

    private static IResult InvalidCursor() =>
        Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["Cursor"] = ["The cursor is not valid."]
        });
}

public record CreateGameRequest(
    string Title,
    string Description,
    int Year,
    IReadOnlyList<string> Genres,
    IReadOnlyList<string> Platforms,
    IReadOnlyList<string>? Developers = null,
    IReadOnlyList<string>? Publishers = null);

public record UpdateGameRequest(
    string Title,
    string Description,
    int Year,
    IReadOnlyList<string> Genres,
    IReadOnlyList<string> Platforms,
    IReadOnlyList<string>? Developers = null,
    IReadOnlyList<string>? Publishers = null);

public record GamesPageResponse(IReadOnlyList<GameDto> Items, string? NextCursor);
