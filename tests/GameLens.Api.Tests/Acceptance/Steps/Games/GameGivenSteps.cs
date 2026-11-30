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
        context.Set(GameTable.ToRequest(dataTable));
    }

    [Given("{int} games exist")]
    public async Task GivenGamesExist(int count)
    {
        await CreateGamesAsync(Enumerable.Range(1, count).Select(number => $"Game {number}"));
    }

    [Given("games {string}, {string} and {string} exist")]
    public async Task GivenNamedGamesExist(string first, string second, string third)
    {
        await CreateGamesAsync([first, second, third]);
    }

    [Given("a game that is not in the catalog")]
    public void GivenAGameThatIsNotInTheCatalog()
    {
        context.Set(Guid.CreateVersion7());
    }

    private async Task CreateGamesAsync(IEnumerable<string> titles)
    {
        var ids = new List<Guid>();

        foreach (var title in titles)
        {
            var request = new CreateGameRequest(title, "An action RPG.", 2011, ["action rpg"], ["pc"]);

            var response = await _client.PostAsJsonAsync("/games", request);
            response.EnsureSuccessStatusCode();

            var game = await response.Content.ReadFromJsonAsync<GameDto>();
            ids.Add(game!.Id);
        }

        context.Set(ids);
    }
}
