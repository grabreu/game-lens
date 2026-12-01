using GameLens.Embeddings.Contracts;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Shouldly;

namespace GameLens.Embeddings.Tests.Unit;

public sealed class EmbeddingServiceTests
{
    [Fact]
    public async Task EmbedAsync_ShouldReturnVector_WhenModelReturnsConfiguredDimensions()
    {
        // Arrange
        var service = CreateService(768, new FakeEmbeddingGenerator(768));

        // Act
        var vector = await service.EmbedAsync("dark metroidvania", CancellationToken.None);

        // Assert
        vector.Length.ShouldBe(768);
    }

    [Fact]
    public async Task EmbedAsync_ShouldThrow_WhenModelReturnsDifferentDimensions()
    {
        // Arrange
        var service = CreateService(768, new FakeEmbeddingGenerator(1024));

        // Act & Assert
        await Should.ThrowAsync<InvalidOperationException>(
            () => service.EmbedAsync("dark metroidvania", CancellationToken.None));
    }

    [Fact]
    public void Options_ShouldBeInvalid_WhenEndpointIsMissing()
    {
        // Arrange
        using var host = CreateHost("", 768, generator: null);

        // Act & Assert
        Should.Throw<OptionsValidationException>(
            () => host.Services.GetRequiredService<IOptions<EmbeddingOptions>>().Value);
    }

    private static IEmbeddingService CreateService(int dimensions, FakeEmbeddingGenerator generator)
    {
        var host = CreateHost("https://example.test/", dimensions, generator);

        return host.Services.GetRequiredService<IEmbeddingService>();
    }

    private static IHost CreateHost(string endpoint, int dimensions, FakeEmbeddingGenerator? generator)
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Configuration["Embeddings:Provider"] = "Ollama";
        builder.Configuration["Embeddings:Endpoint"] = endpoint;
        builder.Configuration["Embeddings:Model"] = "test-model";
        builder.Configuration["Embeddings:Dimensions"] = dimensions.ToString();

        builder.AddEmbeddingsModuleServices();

        if (generator is not null)
        {
            builder.Services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(generator);
        }

        return builder.Build();
    }
}
