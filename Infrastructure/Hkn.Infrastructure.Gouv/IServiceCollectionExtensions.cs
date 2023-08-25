using Hkn.Application.Common.Interfaces;
using Hkn.Infrastructure.Gouv.HttpMessageHandlers;
using Hkn.Infrastructure.Gouv.Options;
using Hkn.Infrastructure.Gouv.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleToAttribute("Hkn.Infrastructure.Gouv.UnitTests")]
namespace Hkn.Infrastructure.Gouv;


public static class IServiceCollectionExtensions
{
    internal static readonly string AddressClientName = "gouv_client_address";
    internal static readonly string InseeClientName = "gouv_client_insee";

    public static IHttpClientBuilder AddGouvAddressClient(
        this IServiceCollection services,
        Action<ApiAdresseOptions>? options = null)
    {
        OptionsBuilder<AddressOptions> optionsBuilder = services.AddOptions<AddressOptions>(AddressOptions.ConfigurationName);

        if (options is not null)
        {
            optionsBuilder = optionsBuilder.Configure(options);
        }

        _ = optionsBuilder.ValidateDataAnnotations();

        IHttpClientBuilder builder = services.AddHttpClient<IAdresseService, AddressService>()
            .ConfigureHttpClient((services, client) =>
            {
                IOptions<AddressOptions> options = services.GetRequiredService<IOptions<AddressOptions>>();
                client.BaseAddress = new Uri(options.Value.BaseAddress.ToString());
            });

        services.AddTransient<IAdresseService, AddressService>();

        return builder;
    }

    public static IHttpClientBuilder AddGouvSirenClient(
        this IServiceCollection services,
        Action<ApiInseeOptions>? options = null)
    {
        services.AddMemoryCache();

        var optionsBuilder = services.AddOptions<ApiInseeOptions>(ApiInseeOptions.ConfigurationName);

        if (options is not null)
        {
            optionsBuilder = optionsBuilder.Configure(options);
        }

        optionsBuilder.ValidateDataAnnotations();

        var builder = services.AddHttpClient<ISireneService, SirenService>(InseeClientName)
            .ConfigureHttpClient((services, client) =>
            {
                var options = services.GetRequiredService<IOptions<ApiInseeOptions>>();
                client.BaseAddress = new Uri(options.Value.BaseAddress.ToString());
            })
            .AddHttpMessageHandler<InseeAuthenticationHandler>();

        services.AddTransient<ISireneService, SirenService>();

        return builder;
    }
}
