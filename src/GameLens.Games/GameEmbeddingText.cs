using GameLens.Games.Models;

namespace GameLens.Games;

internal static class GameEmbeddingText
{
    public static string From(Game game) =>
        $"""
        Title: {game.Title}
        Description: {game.Description}
        Genres: {string.Join(", ", game.Genres)}
        Platforms: {string.Join(", ", game.Platforms)}
        Developers: {string.Join(", ", game.Developers)}
        Publishers: {string.Join(", ", game.Publishers)}
        """;
}
