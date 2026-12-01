using GameLens.Embeddings.Contracts;

namespace GameLens.Api.Tests.Acceptance;

internal sealed class FakeEmbeddingService : IEmbeddingService
{
    public Task<float[]> EmbedAsync(string text, CancellationToken cancellationToken) =>
        Task.FromResult(new float[4]);
}
