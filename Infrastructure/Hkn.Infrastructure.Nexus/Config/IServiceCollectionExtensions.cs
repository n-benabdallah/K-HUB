using Hkn.Application.Common.Interfaces;
using Hkn.Infrastructure.Nexus.Options;
using Hkn.Infrastructure.Nexus.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Hkn.Infrastructure.Nexus.Config;

public static class IServiceCollectionExtensions
{
    public static IServiceCollection AddMicrosoftGraph(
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

        services.AddHttpClient<IBlobStorageService, NexusService>(
            (serviceProvider, configure) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<NexusOptions>>();
            configure.BaseAddress = new Uri(options.Value.BaseAddress);
        });

        services.AddScoped<IBlobStorageService, NexusService>();

        return services;
    }
}
