using Hkn.Core.Authorization;
using Hkn.Presentation.WebApi.Authorizations;

namespace Hkn.Presentation.WebApi.Extensions
{
    public static class IServiceCollectionAuthorizationExtensions
    {
        public static IServiceCollection AddHokenAuthorization(this IServiceCollection services)
        {
            services.AddAuthorization(configure =>
            {
                configure.AddPolicy(NoteEndpointPolicies.GetAll, policy =>
                {
                    policy.RequireAuthenticatedUser();
                });

                configure.AddPolicy(NoteEndpointPolicies.Get, policy =>
                {
                    policy.RequireAuthenticatedUser();
                });

                configure.AddPolicy(NoteEndpointPolicies.Post, policy =>
                {
                    policy.RequireAuthenticatedUser();
                });

                configure.AddPolicy(NoteEndpointPolicies.Update, policy =>
                {
                    policy.RequireAuthenticatedUser();
                });

                configure.AddPolicy(NoteEndpointPolicies.Delete, policy =>
                {
                    policy.RequireAuthenticatedUser();
                });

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
