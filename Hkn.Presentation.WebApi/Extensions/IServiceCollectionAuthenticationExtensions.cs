using Hkn.Presentation.WebApi.AuthHandlers;

namespace Hkn.Presentation.WebApi.Extensions;

public static class IServiceCollectionAuthenticationExtensions
{
    public static IServiceCollection AddHokenAuthentication(this IServiceCollection services)
    {
        // TODO : Ajouter le/les schemas d'authentification
        //services.AddAuthentication();

        _ = services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = DemoAuthDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = DemoAuthDefaults.AuthenticationScheme;
            })
            .AddHokenDemoAuth(DemoAuthDefaults.AuthenticationScheme);

        return services;
    }
}
