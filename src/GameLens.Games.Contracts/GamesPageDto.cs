namespace GameLens.Games.Contracts;

public sealed record GamesPageDto(IReadOnlyList<GameDto> Items, string? ContinuationToken);
