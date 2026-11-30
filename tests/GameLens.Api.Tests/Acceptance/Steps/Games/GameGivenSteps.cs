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

        context.Set(new CreateGameRequest(
            row["Title"],
            row["Description"],
            string.IsNullOrWhiteSpace(row["Year"]) ? 0 : int.Parse(row["Year"]),
            ParseList(row["Genres"]),
            ParseList(row["Platforms"]),
            ParseList(row["Developers"]),
            ParseList(row["Publishers"])));
    }

    [Given("a game exists")]
    public async Task GivenAGameExists()
    {
        var request = new CreateGameRequest(
            "Dark Souls",
            "Challenging action RPG set in a decaying world.",
            2011,
            ["action rpg", "soulslike"],
            ["pc", "ps4"],
            ["fromsoftware"],
            ["bandai namco"]);

        var response = await _client.PostAsJsonAsync("/games", request);

        var game = await response.Content.ReadFromJsonAsync<GameDto>();

        context.Set(request);
        context.Set(game!.Id);
    }

    [Given("{int} games exist")]
    public async Task GivenGamesExist(int count)
    {
        for (var i = 1; i <= count; i++)
        {
            var request = new CreateGameRequest(
                $"Game {i}",
                "An action RPG.",
                2011,
                ["action rpg"],
                ["pc"]);

            var response = await _client.PostAsJsonAsync("/games", request);

            response.EnsureSuccessStatusCode();
        }
    }

    [Given("a non existing game id")]
    public void GivenANonExistingGameId()
    {
        context.Set(Guid.CreateVersion7());
    }

    private static string[] ParseList(string value) =>
        value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
