using System.Reflection;
using System.Text.Json;
using Azure.Identity;
using FluentValidation;
using GameLens.Games.Data;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace GameLens.Games;

public static class GamesModuleExtensions
{
    public static IHostApplicationBuilder AddGamesModuleServices(this IHostApplicationBuilder builder)
    {
        builder.Services.AddOptions<CosmosOptions>()
            .BindConfiguration(CosmosOptions.SectionName)
            .ValidateDataAnnotations()
            .Validate(
                options => options.HasConnection,
                "Set Cosmos:ConnectionString (emulator) or Cosmos:Endpoint (Azure)")
            .ValidateOnStart();

        builder.Services.AddSingleton(sp =>
        {
            var options = sp.GetRequiredService<IOptions<CosmosOptions>>().Value;
            var hasConnectionString = !string.IsNullOrWhiteSpace(options.ConnectionString);

            var clientOptions = new CosmosClientOptions
            {
                UseSystemTextJsonSerializerWithOptions = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                },
                ConnectionMode = hasConnectionString ? ConnectionMode.Gateway : ConnectionMode.Direct
            };

            return hasConnectionString
                ? new CosmosClient(options.ConnectionString, clientOptions)
                : new CosmosClient(options.Endpoint, new DefaultAzureCredential(), clientOptions);
        });

        builder.Services.AddSingleton<CosmosContainers>();

        builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        builder.Services.AddMediator(options =>
        {
            options.ServiceLifetime = ServiceLifetime.Scoped;
            options.PipelineBehaviors = [typeof(ValidationBehavior<,>)];
        });

        return builder;
    }
}
