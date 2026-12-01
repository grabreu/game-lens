using GameLens.Embeddings.Contracts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace GameLens.Api.Tests.Acceptance;

public sealed class AcceptanceTestFactory(string connectionString) : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("Cosmos:ConnectionString", connectionString);
        builder.UseSetting("Embeddings:Provider", "Ollama");
        builder.UseSetting("Embeddings:Endpoint", "http://localhost:11434/v1/");
        builder.UseSetting("Embeddings:Model", "nomic-embed-text");
        builder.UseSetting("Embeddings:Dimensions", "768");

        builder.ConfigureTestServices(services => services.AddSingleton<IEmbeddingService, FakeEmbeddingService>());
    }
}
