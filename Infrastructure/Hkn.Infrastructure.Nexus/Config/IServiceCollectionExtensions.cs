using Hkn.Application.Common.Interfaces;
using Hkn.Infrastructure.Nexus.Options;
using Hkn.Infrastructure.Nexus.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Net.Http;

namespace Hkn.Infrastructure.Nexus.Config;

public static class IServiceCollectionExtensions
{
    public static IHttpClientBuilder AddNexus(
        this IServiceCollection services,
        Action<NexusOptions>? options = null)
    {
        OptionsBuilder<NexusOptions> optionsBuilder =
                services.AddOptions<NexusOptions>(NexusOptions.ConfigurationName);

        if (options is not null)
        {
            optionsBuilder = optionsBuilder.Configure(options);
        }

        _ = optionsBuilder.ValidateDataAnnotations();

        services.AddTransient<IBlobStorageService, NexusService>();

        var builder = services.AddHttpClient<IBlobStorageService, NexusService>()
            .ConfigureHttpClient(
            (services, client) =>
            {
                IConfiguration configuration = services.GetRequiredService<IConfiguration>();
                IOptions<NexusOptions> options = services
                    .GetRequiredService<IOptions<NexusOptions>>();
                client.BaseAddress = new Uri(configuration.GetValue<string>("Nexus:BaseAddress"));
                client.DefaultRequestHeaders.Authorization =
                new BasicAuthenticationHeaderValue("admin", "Test1234*");
            });

        return builder;
    }
}
