using GameLens.Embeddings.Contracts;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Shouldly;

namespace GameLens.Embeddings.Tests;

public sealed class EmbeddingServiceTests
{
    [Fact]
    public async Task EmbedAsync_ShouldReturnVector_WhenModelReturnsConfiguredDimensions()
    {
        // Arrange
        var generator = new FakeEmbeddingGenerator(1536);
        var service = CreateService("AzureOpenAI", 1536, generator);

        // Act
        var vector = await service.EmbedAsync("dark metroidvania", CancellationToken.None);

        // Assert
        vector.Length.ShouldBe(1536);
    }

    [Fact]
    public async Task EmbedAsync_ShouldThrow_WhenModelReturnsDifferentDimensions()
    {
        // Arrange
        var service = CreateService("Ollama", 768, new FakeEmbeddingGenerator(1024));

        // Act & Assert
        await Should.ThrowAsync<InvalidOperationException>(
            () => service.EmbedAsync("dark metroidvania", CancellationToken.None));
    }

    [Fact]
    public async Task EmbedAsync_ShouldRequestConfiguredDimensions_WhenProviderIsAzureOpenAI()
    {
        // Arrange
        var generator = new FakeEmbeddingGenerator(512);
        var service = CreateService("AzureOpenAI", 512, generator);

        // Act
        await service.EmbedAsync("dark metroidvania", CancellationToken.None);

        // Assert
        generator.LastOptions.ShouldNotBeNull();
        generator.LastOptions.Dimensions.ShouldBe(512);
    }

    [Fact]
    public async Task EmbedAsync_ShouldNotRequestDimensions_WhenProviderIsOllama()
    {
        // Arrange
        var generator = new FakeEmbeddingGenerator(768);
        var service = CreateService("Ollama", 768, generator);

        // Act
        await service.EmbedAsync("dark metroidvania", CancellationToken.None);

        // Assert
        generator.LastOptions.ShouldBeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task EmbedAsync_ShouldThrow_WhenTextIsBlank(string text)
    {
        // Arrange
        var service = CreateService("Ollama", 768, new FakeEmbeddingGenerator(768));

        // Act & Assert
        await Should.ThrowAsync<ArgumentException>(
            () => service.EmbedAsync(text, CancellationToken.None));
    }

    [Theory]
    [InlineData("", "text-embedding-3-small", "1536")]
    [InlineData("https://example.openai.azure.com/", "", "1536")]
    [InlineData("https://example.openai.azure.com/", "text-embedding-3-small", "0")]
    public void Options_ShouldBeInvalid_WhenARequiredSettingIsMissing(string endpoint, string model, string dimensions)
    {
        // Arrange
        using var host = CreateHost("AzureOpenAI", endpoint, model, dimensions, generator: null);

        // Act & Assert
        Should.Throw<OptionsValidationException>(
            () => host.Services.GetRequiredService<IOptions<EmbeddingOptions>>().Value);
    }

    private static IEmbeddingService CreateService(
        string provider,
        int dimensions,
        FakeEmbeddingGenerator generator)
    {
        var host = CreateHost(
            provider,
            "https://example.test/",
            "test-model",
            dimensions.ToString(),
            generator);

        return host.Services.GetRequiredService<IEmbeddingService>();
    }

    private static IHost CreateHost(
        string provider,
        string endpoint,
        string model,
        string dimensions,
        FakeEmbeddingGenerator? generator)
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Configuration["Embeddings:Provider"] = provider;
        builder.Configuration["Embeddings:Endpoint"] = endpoint;
        builder.Configuration["Embeddings:Model"] = model;
        builder.Configuration["Embeddings:Dimensions"] = dimensions;

        builder.AddEmbeddingsModuleServices();

        if (generator is not null)
        {
            builder.Services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(generator);
        }

        return builder.Build();
    }
}
