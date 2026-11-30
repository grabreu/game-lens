using System.Net;
using GameLens.Api.Apis;
using GameLens.Games.Contracts;
using Reqnroll;
using Shouldly;

namespace GameLens.Api.Tests.Acceptance.Steps.Games;

[Binding]
public sealed class GameThenSteps(ScenarioContext context)
{
    [Then("the game should be created")]
    public void ThenTheGameShouldBeCreated()
    {
        var response = context.Get<HttpResponseMessage>();

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
    }

    [Then("the created game details should be returned")]
    public async Task ThenTheCreatedGameDetailsShouldBeReturned()
    {
        var request = context.Get<CreateGameRequest>();
        var response = context.Get<HttpResponseMessage>();

        var game = await response.Content.ReadFromJsonAsync<GameDto>();

        game.ShouldNotBeNull();
        game.Id.ShouldNotBe(Guid.Empty);
        game.Title.ShouldBe(request.Title);
        game.Description.ShouldBe(request.Description);
        game.Year.ShouldBe(request.Year);
        game.Genres.ShouldBe(request.Genres);
        game.Platforms.ShouldBe(request.Platforms);
        game.Developers.ShouldBe(request.Developers ?? []);
        game.Publishers.ShouldBe(request.Publishers ?? []);

        response.Headers.Location.ShouldNotBeNull();
        response.Headers.Location.OriginalString.ShouldBe($"/games/{game.Id}");
    }

    [Then("the game should be returned")]
    public async Task ThenTheGameShouldBeReturned()
    {
        var id = context.Get<Guid>();
        var request = context.Get<CreateGameRequest>();
        var response = context.Get<HttpResponseMessage>();

        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var game = await response.Content.ReadFromJsonAsync<GameDto>();

        game.ShouldNotBeNull();
        game.Id.ShouldBe(id);
        game.Title.ShouldBe(request.Title);
        game.Description.ShouldBe(request.Description);
        game.Year.ShouldBe(request.Year);
        game.Genres.ShouldBe(request.Genres);
        game.Platforms.ShouldBe(request.Platforms);
        game.Developers.ShouldBe(request.Developers ?? []);
        game.Publishers.ShouldBe(request.Publishers ?? []);
    }

    [Then("a page of {int} games should be returned with more games available")]
    public async Task ThenAPageOfGamesShouldBeReturnedWithMoreGamesAvailable(int count)
    {
        var response = context.Get<HttpResponseMessage>();

        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var page = await response.Content.ReadFromJsonAsync<GamesPageResponse>();

        page.ShouldNotBeNull();
        page.Items.Count.ShouldBe(count);
        page.NextCursor.ShouldNotBeNull();
    }

    [Then("the next page of games should be returned")]
    public async Task ThenTheNextPageOfGamesShouldBeReturned()
    {
        var response = context.Get<HttpResponseMessage>();

        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var page = await response.Content.ReadFromJsonAsync<GamesPageResponse>();

        page.ShouldNotBeNull();
        page.Items.ShouldNotBeEmpty();
    }

    [Then("the game should not be found")]
    public void ThenTheGameShouldNotBeFound()
    {
        var response = context.Get<HttpResponseMessage>();

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }
}
