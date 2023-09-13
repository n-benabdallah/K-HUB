using GeoRisques;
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
    internal static readonly string GasparGeoRisquesClientName = "gouv_client_georisques_gaspard";
    internal static readonly string GeoRisquesClientName = "gouv_client_georisques";

    public static IHttpClientBuilder AddGouvAddressClient(
        this IServiceCollection services,
        Action<ApiAdresseOptions>? options = null)
    {
        OptionsBuilder<ApiAdresseOptions> optionsBuilder = 
            services.AddOptions<ApiAdresseOptions>(ApiAdresseOptions.ConfigurationName);

        if (options is not null)
        {
            optionsBuilder = optionsBuilder.Configure(options);
        }

        _ = optionsBuilder.ValidateDataAnnotations();

        services.AddTransient<IAdresseService, AddressService>();

        IHttpClientBuilder builder = services.AddHttpClient<IAdresseService, AddressService>()
            .ConfigureHttpClient((services, client) =>
            {
                IOptions<ApiAdresseOptions> options = services.GetRequiredService<IOptions<ApiAdresseOptions>>();
                client.BaseAddress = new Uri(options.Value.BaseAddress.ToString());
            });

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

    public static IServiceCollection AddGouvGeoRisquesClient(
        this IServiceCollection services,
        Action<ApiGeoRisquesOptions>? options = null)
    {
        var optionsBuilder = services.AddOptions<ApiGeoRisquesOptions>(ApiGeoRisquesOptions.ConfigurationName);

        if (options is not null)
        {
            optionsBuilder = optionsBuilder.Configure(options);
        }

        optionsBuilder.ValidateDataAnnotations();

        services.AddHttpClient<V1Client>(GeoRisquesClientName)
            .ConfigureHttpClient((services, client) =>
            {
                var options = services.GetRequiredService<IOptions<ApiGeoRisquesOptions>>();
                client.BaseAddress = new Uri(options.Value.BaseAddress.ToString());
            });

        services.AddHttpClient<GasparClient>(GasparGeoRisquesClientName)
            .ConfigureHttpClient((services, client) =>
            {
                var options = services.GetRequiredService<IOptions<ApiGeoRisquesOptions>>();
                client.BaseAddress = new Uri(options.Value.BaseAddress.ToString());
            });

        services.AddTransient<GasparClient>();
        services.AddTransient<V1Client>();
        services.AddTransient<IRisquesGeographiquesService, GeoRisquesService>();

        return services;
    }
}
