using Hkn.Application.Common.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Hkn.Infrastructure.Gouv;

public static class IServiceCollectionExtensions
{
    public static IHttpClientBuilder AddGouvClients(this IServiceCollection services, Action<AddressOptions> options = null)
    {
        var optionsBuilder = services.AddOptions<AddressOptions>(AddressOptions.ConfigurationName);

        if (options is not null)
        {
            optionsBuilder = optionsBuilder.Configure(options);
        }

        optionsBuilder.ValidateDataAnnotations();

        var builder = services.AddHttpClient<IAdresseService, AddressService>()
            .ConfigureHttpClient((services, client) =>
            {
                var options = services.GetRequiredService<IOptions<AddressOptions>>();
                client.BaseAddress = new Uri(options.Value.BaseAddress.ToString());
            });

        return builder;
    }
}
