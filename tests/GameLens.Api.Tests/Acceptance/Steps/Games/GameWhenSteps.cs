using GameLens.Api.Apis;
using Reqnroll;

namespace GameLens.Api.Tests.Acceptance.Steps.Games;

[Binding]
public sealed class GameWhenSteps(ScenarioContext context)
{
    private readonly HttpClient _client = context.Get<HttpClient>();

    [When("I create the game")]
    public async Task WhenICreateTheGame()
    {
        var request = context.Get<CreateGameRequest>();

        var response = await _client.PostAsJsonAsync("/games", request);

        context.Set(response);
    }

    [When("I list the games with page size {int}")]
    public async Task WhenIListTheGamesWithPageSize(int pageSize)
    {
        var response = await _client.GetAsync($"/games?pageSize={pageSize}");

        context.Set(response);
    }

    [When("I list the next page")]
    public async Task WhenIListTheNextPage()
    {
        var firstPage = await context.Get<HttpResponseMessage>().Content.ReadFromJsonAsync<GamesPageResponse>();

        var response = await _client.GetAsync($"/games?cursor={firstPage!.NextCursor}");

        context.Set(response);
    }

    [When("I list the games with cursor {string}")]
    public async Task WhenIListTheGamesWithCursor(string cursor)
    {
        var response = await _client.GetAsync($"/games?cursor={Uri.EscapeDataString(cursor)}");

        context.Set(response);
    }

    [When("I request the game")]
    public async Task WhenIRequestTheGame()
    {
        var id = context.Get<Guid>();

        var response = await _client.GetAsync($"/games/{id}");

        context.Set(response);
    }
}
