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
                    policy.RequireAssertion(x => true);
                });

                configure.AddPolicy(NoteEndpointPolicies.Get, policy =>
                {
                    policy.RequireAssertion(x => true);
                });

                configure.AddPolicy(NoteEndpointPolicies.Post, policy =>
                {
                    policy.RequireAssertion(x => true);
                });

                configure.AddPolicy(NoteEndpointPolicies.Update, policy =>
                {
                    policy.RequireAssertion(x => true);
                });

                configure.AddPolicy(NoteEndpointPolicies.Delete, policy =>
                {
                    policy.RequireAssertion(x => true);
                });

                configure.AddPolicy(NoteResourcePolicies.Read, policy =>
                {
                    policy.RequireAssertion(x => true);
                });

                configure.AddPolicy(NoteResourcePolicies.Create, policy =>
                {
                    policy.RequireAssertion(x => true);
                });

                configure.AddPolicy(NoteResourcePolicies.Update, policy =>
                {
                    policy.RequireAssertion(x => true);
                });

                configure.AddPolicy(NoteResourcePolicies.Delete, policy =>
                {
                    policy.RequireAssertion(x => true);
                });
            });

            return services;
        }
    }
}
