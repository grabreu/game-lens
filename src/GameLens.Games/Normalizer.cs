namespace GameLens.Games;

internal static class Normalizer
{
    public static List<string> List(IEnumerable<string>? values) =>
        [.. (values ?? []).Select(value => value.Trim().ToLowerInvariant()).Distinct()];
}
