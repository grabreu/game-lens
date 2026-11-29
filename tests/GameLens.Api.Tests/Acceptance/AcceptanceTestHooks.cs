using GameLens.Games.Data;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Reqnroll;
using Testcontainers.CosmosDb;

namespace GameLens.Api.Tests.Acceptance;

[Binding]
public sealed class AcceptanceTestHooks(ScenarioContext scenarioContext)
{
    private static readonly CosmosDbContainer s_container =
        new CosmosDbBuilder("mcr.microsoft.com/cosmosdb/linux/azure-cosmos-emulator:vnext-latest").Build();
    private static AcceptanceTestFactory s_factory = null!;

    [BeforeTestRun]
    public static async Task BeforeTestRun()
    {
        await s_container.StartAsync();

        s_factory = new AcceptanceTestFactory(s_container.GetConnectionString());

        var options = s_factory.Services.GetRequiredService<IOptions<CosmosOptions>>().Value;
        var client = s_factory.Services.GetRequiredService<CosmosClient>();

        var database = await client.CreateDatabaseIfNotExistsAsync(options.DatabaseName);
        await database.Database.CreateContainerIfNotExistsAsync(options.GamesContainerName, "/id");
    }

    [BeforeScenario]
    public void BeforeScenario()
    {
        scenarioContext.Set(s_factory.CreateClient());
    }

    [AfterScenario]
    public void AfterScenario()
    {
        scenarioContext.Get<HttpClient>().Dispose();
    }

    [AfterTestRun]
    public static async Task AfterTestRun()
    {
        await s_factory.DisposeAsync();
        await s_container.DisposeAsync();
    }
}
