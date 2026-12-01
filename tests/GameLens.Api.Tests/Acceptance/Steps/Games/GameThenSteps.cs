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
        response.Headers.Location.ShouldNotBeNull();
    }

    [Then("the game should be deleted")]
    public void ThenTheGameShouldBeDeleted()
    {
        var response = context.Get<HttpResponseMessage>();

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }

    [Then("the game should be updated")]
    public void ThenTheGameShouldBeUpdated()
    {
        var response = context.Get<HttpResponseMessage>();

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Then("the game I get should match the details I sent")]
    public async Task ThenTheGameIGetShouldMatchTheDetailsISent()
    {
        var request = context.Get<CreateGameRequest>();
        var response = context.Get<HttpResponseMessage>();

        response.StatusCode.ShouldBe(HttpStatusCode.OK);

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
    }

    [Then("the game should have genres {string}, platforms {string} and developers {string}")]
    public async Task ThenTheGameShouldHaveGenresPlatformsAndDevelopers(
        string genres,
        string platforms,
        string developers)
    {
        var response = context.Get<HttpResponseMessage>();

        var game = await response.Content.ReadFromJsonAsync<GameDto>();

        game.ShouldNotBeNull();
        game.Genres.ShouldBe(ParseList(genres));
        game.Platforms.ShouldBe(ParseList(platforms));
        game.Developers.ShouldBe(ParseList(developers));
    }

    [Then("every game I registered should have appeared exactly once")]
    public void ThenEveryGameIRegisteredShouldHaveAppearedExactlyOnce()
    {
        var registeredIds = context.Get<List<Guid>>();
        var browsedIds = context.Get<List<GameDto>>().Select(game => game.Id).ToList();

        browsedIds.ShouldBeUnique();
        registeredIds.ShouldBeSubsetOf(browsedIds);
    }

    [Then("the games {string}, {string} and {string} should be listed in that order")]
    public void ThenTheGamesShouldBeListedInThatOrder(string first, string second, string third)
    {
        string[] expected = [first, second, third];

        var titles = context.Get<List<GameDto>>()
            .Select(game => game.Title)
            .Where(expected.Contains)
            .ToList();

        titles.ShouldBe(expected);
    }

    [Then("only the games {string} and {string} should be found")]
    public void ThenOnlyTheGamesShouldBeFound(string first, string second)
    {
        var titles = context.Get<List<GameDto>>().Select(game => game.Title).ToList();

        titles.ShouldBe([first, second]);
    }

    [Then("the game should not be found")]
    public void ThenTheGameShouldNotBeFound()
    {
        var response = context.Get<HttpResponseMessage>();

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    private static string[] ParseList(string value) =>
        value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
