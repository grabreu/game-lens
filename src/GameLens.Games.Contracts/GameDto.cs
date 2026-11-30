namespace GameLens.Games.Contracts;

public sealed record GameDto(
    Guid Id,
    string Title,
    string Description,
    int Year,
    IReadOnlyList<string> Genres,
    IReadOnlyList<string> Platforms,
    IReadOnlyList<string> Developers,
    IReadOnlyList<string> Publishers);
