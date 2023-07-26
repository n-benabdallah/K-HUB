using Hkn.Core.Authorization;

namespace Hkn.Presentation.WebApi.Extensions
{
    public static class IServiceCollectionAuthorizationExtensions
    {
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
