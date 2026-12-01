using System.ComponentModel.DataAnnotations;

namespace GameLens.Embeddings;

public enum EmbeddingProvider
{
    AzureOpenAI,
    Ollama
}

public sealed class EmbeddingOptions
{
    public const string SectionName = "Embeddings";

    public EmbeddingProvider Provider { get; init; } = EmbeddingProvider.AzureOpenAI;

    [Required] public string Endpoint { get; init; } = string.Empty;
    [Required] public string Model { get; init; } = string.Empty;
    [Range(1, 4096)] public int Dimensions { get; init; }
}
