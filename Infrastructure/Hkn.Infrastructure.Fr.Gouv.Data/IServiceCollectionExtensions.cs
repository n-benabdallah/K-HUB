using Hkn.Application.Common.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Infrastructure.Fr.Gouv.Data;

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
