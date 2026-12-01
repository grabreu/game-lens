using System.Security.Cryptography;
using System.Text;
using GameLens.Embeddings.Contracts;

namespace GameLens.Games.Tests.Functional;

public sealed class FakeEmbeddingService : IEmbeddingService
{
    public const int Dimensions = 4;

    public static float[] VectorFor(string text)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(text));
        return [.. Enumerable.Range(0, Dimensions).Select(index => (float)hash[index])];
    }

    public Task<float[]> EmbedAsync(string text, CancellationToken cancellationToken) =>
        Task.FromResult(VectorFor(text));
}
