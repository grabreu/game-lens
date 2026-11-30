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

        string Column(string name, string fallback) => dataTable.Header.Contains(name) ? row[name] : fallback;

        var year = Column("Year", "2011");

        context.Set(new CreateGameRequest(
            Column("Title", "Dark Souls"),
            Column("Description", "Challenging action RPG set in a decaying world."),
            string.IsNullOrWhiteSpace(year) ? 0 : int.Parse(year),
            ParseList(Column("Genres", "action rpg")),
            ParseList(Column("Platforms", "pc")),
            ParseList(Column("Developers", string.Empty)),
            ParseList(Column("Publishers", string.Empty))));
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

    private static string[] ParseList(string value) =>
        value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
