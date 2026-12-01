using GameLens.Embeddings.Contracts;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;

namespace GameLens.Embeddings;

internal sealed class EmbeddingService(
    IEmbeddingGenerator<string, Embedding<float>> generator,
    IOptions<EmbeddingOptions> options) : IEmbeddingService
{
    public async Task<float[]> EmbedAsync(string text, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);

        var settings = options.Value;

        var generationOptions = settings.Provider == EmbeddingProvider.AzureOpenAI
            ? new EmbeddingGenerationOptions { Dimensions = settings.Dimensions }
            : null;

        var vector = (await generator.GenerateVectorAsync(text, generationOptions, cancellationToken)).ToArray();

        if (vector.Length != settings.Dimensions)
        {
            throw new InvalidOperationException(
                $"The embedding model returned {vector.Length} dimensions but Embeddings:Dimensions is {settings.Dimensions}.");
        }

        return vector;
    }
}
