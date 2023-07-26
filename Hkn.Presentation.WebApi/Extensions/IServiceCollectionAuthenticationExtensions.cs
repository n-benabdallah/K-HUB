using Hkn.Core.Authorization;

namespace Hkn.Presentation.WebApi.Extensions
{
    public static class IServiceCollectionAuthenticationExtensions
    {
        public static IServiceCollection AddHokenAuthentication(this IServiceCollection services)
        {
            // TODO : Ajouter le/les schemas d'authentification
            //services.AddAuthentication();

            return services;
        }
    }
}
