using GameLens.Api.Apis;
using GameLens.Games.Contracts;
using Reqnroll;

namespace GameLens.Api.Tests.Acceptance.Steps.Games;

[Binding]
public sealed class GameGivenSteps(ScenarioContext context)
{
    private readonly HttpClient _client = context.Get<HttpClient>();

    [Given("the following game data")]
    public void GivenTheFollowingGameData(DataTable dataTable)
    {
        var row = dataTable.Rows[0];

        context.Set(new CreateGameRequest(row["Title"]));
    }

    [Given("a game exists")]
    public async Task GivenAGameExists()
    {
        var request = new CreateGameRequest("Dark Souls");

        var response = await _client.PostAsJsonAsync("/games", request);

        var game = await response.Content.ReadFromJsonAsync<GameDto>();

        context.Set(request);
        context.Set(game!.Id);
    }

    [Given("a non existing game id")]
    public void GivenANonExistingGameId()
    {
        context.Set(Guid.NewGuid());
    }
}
