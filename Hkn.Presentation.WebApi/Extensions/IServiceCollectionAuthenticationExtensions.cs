using Hkn.Core.Authorization;
using Hkn.Presentation.WebApi.AuthHandlers;

namespace Hkn.Presentation.WebApi.Extensions
{
    public static class IServiceCollectionAuthenticationExtensions
    {
        public static IServiceCollection AddHokenAuthentication(this IServiceCollection services)
        {
            // TODO : Ajouter le/les schemas d'authentification
            //services.AddAuthentication();

            services.AddAuthentication(DemoAuthDefaults.AuthenticationScheme)
                .AddHokenDemoAuth(DemoAuthDefaults.AuthenticationScheme);

            return services;
        }
    }
}
