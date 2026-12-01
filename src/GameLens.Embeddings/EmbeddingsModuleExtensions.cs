using System.ClientModel;
using Azure.AI.OpenAI;
using Azure.Identity;
using GameLens.Embeddings.Contracts;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using OpenAI;

namespace GameLens.Embeddings;

public static class EmbeddingsModuleExtensions
{
    public static IHostApplicationBuilder AddEmbeddingsModuleServices(this IHostApplicationBuilder builder)
    {
        builder.Services.AddOptions<EmbeddingOptions>()
            .BindConfiguration(EmbeddingOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        builder.Services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(sp =>
        {
            var options = sp.GetRequiredService<IOptions<EmbeddingOptions>>().Value;
            var endpoint = new Uri(options.Endpoint);

            OpenAIClient client = options.Provider == EmbeddingProvider.AzureOpenAI
                ? new AzureOpenAIClient(endpoint, new DefaultAzureCredential())
                : new OpenAIClient(new ApiKeyCredential("ollama"), new OpenAIClientOptions { Endpoint = endpoint });

            return client.GetEmbeddingClient(options.Model).AsIEmbeddingGenerator();
        });

        builder.Services.AddSingleton<IEmbeddingService, EmbeddingService>();

        return builder;
    }
}
