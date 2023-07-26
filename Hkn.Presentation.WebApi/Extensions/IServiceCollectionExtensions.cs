using Hkn.Core.Authorization;

namespace Hkn.Presentation.WebApi.Extensions
{
    public static class IServiceCollectionExtensions
    {
        public static IServiceCollection AddHokenAuthentication(this IServiceCollection services)
        {
            // TODO : Ajouter le/les schemas d'authentification
            //services.AddAuthentication();

            return services;
        }

        public static IServiceCollection AddHokenAuthorization(this IServiceCollection services)
        {
            services.AddAuthorization(configure =>
            {
                configure.AddPolicy(NoteResourcePolicies.Read, policy =>
                {
                    policy.RequireAuthenticatedUser();
                });

                configure.AddPolicy(NoteResourcePolicies.Create, policy =>
                {
                    policy.RequireAuthenticatedUser();
                });

                configure.AddPolicy(NoteResourcePolicies.Update, policy =>
                {
                    policy.RequireAuthenticatedUser();
                });

                configure.AddPolicy(NoteResourcePolicies.Delete, policy =>
                {
                    policy.RequireAuthenticatedUser();
                });
            });

            return services;
        }
    }
}
