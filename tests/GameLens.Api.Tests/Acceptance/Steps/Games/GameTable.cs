using GameLens.Api.Apis;
using Reqnroll;

namespace GameLens.Api.Tests.Acceptance.Steps.Games;

internal static class GameTable
{
    public static CreateGameRequest ToRequest(DataTable dataTable)
    {
        var row = dataTable.Rows[0];

        string Column(string name, string fallback) => dataTable.Header.Contains(name) ? row[name] : fallback;

        var year = Column("Year", "2011");

        return new CreateGameRequest(
            Column("Title", "Dark Souls"),
            Column("Description", "Challenging action RPG set in a decaying world."),
            string.IsNullOrWhiteSpace(year) ? 0 : int.Parse(year),
            ParseList(Column("Genres", "action rpg")),
            ParseList(Column("Platforms", "pc")),
            ParseList(Column("Developers", string.Empty)),
            ParseList(Column("Publishers", string.Empty)));
    }

    private static string[] ParseList(string value) =>
        value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
