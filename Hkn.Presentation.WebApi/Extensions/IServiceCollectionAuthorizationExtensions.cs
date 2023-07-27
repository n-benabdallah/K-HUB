using Hkn.Core.Authorization;
using Hkn.Presentation.WebApi.Authorizations;
using Hkn.Presentation.WebApi.Extensions.Authorizations;

namespace Hkn.Presentation.WebApi.Extensions
{
    public static class IServiceCollectionAuthorizationExtensions
    {
        public static IServiceCollection AddHokenAuthorization(this IServiceCollection services)
        {
            services.AddAuthorization(configure =>
            {
                configure.AddNoteAuthorizations();
                configure.AddProjetAuthorizations();
            });

            return services;
        }
    }
}
