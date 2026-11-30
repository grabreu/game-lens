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

    [When("I request the game")]
    public async Task WhenIRequestTheGame()
    {
        var id = context.Get<Guid>();

        var response = await _client.GetAsync($"/games/{id}");

        context.Set(response);
    }
}
