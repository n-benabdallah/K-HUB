using Azure.Identity;
using Hkn.Infrastructure.Cloud.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Graph;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Infrastructure.Cloud.Config;

public static class IServiceCollectionExtensions
{
    public static IServiceCollection AddMicrosoftGraph(
        this IServiceCollection services,
        Action<MicrosoftGraphOptions>? options = null)
    {
        OptionsBuilder<MicrosoftGraphOptions> optionsBuilder =
                services.AddOptions<MicrosoftGraphOptions>(MicrosoftGraphOptions.ConfigurationName);

        if (options is not null)
        {
            optionsBuilder = optionsBuilder.Configure(options);
        }

        _ = optionsBuilder.ValidateDataAnnotations();

        services.AddScoped<GraphServiceClient>(serviceProvider =>
        {
            IOptions<MicrosoftGraphOptions> options = serviceProvider
            .GetRequiredService<IOptions<MicrosoftGraphOptions>>();
            var clientOptions = 
                new ClientSecretCredentialOptions
                {
                    AuthorityHost = AzureAuthorityHosts.AzurePublicCloud
                };

            var clientSecretCredential = 
                new ClientSecretCredential(
                    options.Value.TenantId,
                    options.Value.ClientId,
                    options.Value.ClientSecret,
                    clientOptions
                );

            return new GraphServiceClient(
                clientSecretCredential, 
                options.Value.Scopes);
        });

        return services;
    }
}
