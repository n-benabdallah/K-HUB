using Hkn.Application.Common.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Hkn.Infrastructure.Gouv;

public static class IServiceCollectionExtensions
{
    public static IHttpClientBuilder AddDataGouvFrClient(this IServiceCollection services, Action<AddressOptions> options = null)
    {
        services.AddOptions<AddressOptions>(AddressOptions.ConfigurationName)
            .Configure(options)
            .ValidateDataAnnotations();

        var builder = services.AddHttpClient<IAddresseService, AddressService>()
            .ConfigureHttpClient((services, client) =>
            {
                var options = services.GetRequiredService<IOptions<AddressOptions>>();
                client.BaseAddress = new Uri(options.Value.BaseAddress.ToString());
            });

        return builder;
    }
}
