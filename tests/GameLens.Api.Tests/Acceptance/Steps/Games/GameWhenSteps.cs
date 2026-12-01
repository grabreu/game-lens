using GameLens.Api.Apis;
using GameLens.Games.Contracts;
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

        if (response.Headers.Location is { } location)
        {
            context.Set(location);
        }

        context.Set(response);
    }

    [When("I request the created game")]
    [When("I request the deleted game")]
    public async Task WhenIRequestTheCreatedGame()
    {
        var response = await _client.GetAsync(context.Get<Uri>());

        context.Set(response);
    }

    [When("I change the created game to the following game data")]
    public async Task WhenIChangeTheCreatedGame(DataTable dataTable)
    {
        var response = await _client.PutAsJsonAsync(context.Get<Uri>(), ChangeTo(dataTable));

        context.Set(response);
    }

    [When("I change the game to the following game data")]
    public async Task WhenIChangeTheGame(DataTable dataTable)
    {
        var id = context.Get<Guid>();

        var response = await _client.PutAsJsonAsync($"/games/{id}", ChangeTo(dataTable));

        context.Set(response);
    }

    [When("I delete the created game")]
    public async Task WhenIDeleteTheCreatedGame()
    {
        var response = await _client.DeleteAsync(context.Get<Uri>());

        context.Set(response);
    }

    [When("I delete the game")]
    public async Task WhenIDeleteTheGame()
    {
        var id = context.Get<Guid>();

        var response = await _client.DeleteAsync($"/games/{id}");

        context.Set(response);
    }

    [When("I request the game")]
    public async Task WhenIRequestTheGame()
    {
        var id = context.Get<Guid>();

        var response = await _client.GetAsync($"/games/{id}");

        context.Set(response);
    }

    [When("I browse the catalog {int} games at a time")]
    public async Task WhenIBrowseTheCatalog(int pageSize)
    {
        var games = new List<GameDto>();
        string? cursor = null;

        do
        {
            var url = cursor is null ? $"/games?pageSize={pageSize}" : $"/games?pageSize={pageSize}&cursor={cursor}";
            var page = await _client.GetFromJsonAsync<GamesPageResponse>(url);

            games.AddRange(page!.Items);
            cursor = page.NextCursor;
        }
        while (cursor is not null);

        context.Set(games);
    }

    [When("I search the catalog for {string}")]
    public async Task WhenISearchTheCatalogFor(string title)
    {
        var games = new List<GameDto>();
        string? cursor = null;

        do
        {
            var url = $"/games?pageSize=2&title={Uri.EscapeDataString(title)}";
            if (cursor is not null)
            {
                url += $"&cursor={cursor}";
            }

            var page = await _client.GetFromJsonAsync<GamesPageResponse>(url);

            games.AddRange(page!.Items);
            cursor = page.NextCursor;
        }
        while (cursor is not null);

        context.Set(games);
    }

    [When("I search the catalog with a blank title")]
    public async Task WhenISearchTheCatalogWithABlankTitle()
    {
        var response = await _client.GetAsync("/games?title=%20%20");

        context.Set(response);
    }

    [When("I browse the catalog with page size {int}")]
    public async Task WhenIBrowseTheCatalogWithPageSize(int pageSize)
    {
        var response = await _client.GetAsync($"/games?pageSize={pageSize}");

        context.Set(response);
    }

    [When("I browse the catalog with cursor {string}")]
    public async Task WhenIBrowseTheCatalogWithCursor(string cursor)
    {
        var response = await _client.GetAsync($"/games?cursor={Uri.EscapeDataString(cursor)}");

        context.Set(response);
    }

    private UpdateGameRequest ChangeTo(DataTable dataTable)
    {
        var data = GameTable.ToRequest(dataTable);

        context.Set(data);

        return new UpdateGameRequest(
            data.Title,
            data.Description,
            data.Year,
            data.Genres,
            data.Platforms,
            data.Developers,
            data.Publishers);
    }
}
