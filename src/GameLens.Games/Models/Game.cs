namespace GameLens.Games.Models;

public sealed class Game
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Year { get; set; }
    public List<string> Genres { get; set; } = [];
    public List<string> Platforms { get; set; } = [];
    public List<string> Developers { get; set; } = [];
    public List<string> Publishers { get; set; } = [];
    public float[] Embedding { get; set; } = [];
}
