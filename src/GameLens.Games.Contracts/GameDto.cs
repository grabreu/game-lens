namespace GameLens.Games.Contracts;

public sealed record GameDto(
    Guid Id,
    string Title,
    string Description,
    IReadOnlyList<string> Genres,
    IReadOnlyList<string> Platforms,
    int Year);
