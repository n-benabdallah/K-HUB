using Hkn.Core.Authorization;
using Hkn.Presentation.WebApi.Authorizations;
using Microsoft.AspNetCore.Authorization;

namespace Hkn.Presentation.WebApi.Extensions.Authorizations
{
    public static class ProjetExtensions
    {
        public static AuthorizationOptions AddProjetAuthorizations(this AuthorizationOptions options)
        {
            options.AddPolicy(ProjetEndpointPolicies.GetAll, policy =>
            {
                policy.RequireAuthenticatedUser();
            });

            options.AddPolicy(ProjetEndpointPolicies.Get, policy =>
            {
                policy.RequireAuthenticatedUser();
            });

            options.AddPolicy(ProjetEndpointPolicies.Post, policy =>
            {
                policy.RequireAuthenticatedUser();
            });

            options.AddPolicy(ProjetEndpointPolicies.Update, policy =>
            {
                policy.RequireAuthenticatedUser();
            });

            options.AddPolicy(ProjetEndpointPolicies.Delete, policy =>
            {
                policy.RequireAuthenticatedUser();
            });

            options.AddPolicy(ProjetResourcePolicies.Read, policy =>
            {
                policy.RequireAuthenticatedUser();
            });

            options.AddPolicy(ProjetResourcePolicies.Create, policy =>
            {
                policy.RequireAuthenticatedUser();
            });

            options.AddPolicy(ProjetResourcePolicies.Update, policy =>
            {
                policy.RequireAuthenticatedUser(); policy.RequireAssertion(x => true);
            });

            options.AddPolicy(ProjetResourcePolicies.Delete, policy =>
            {
                policy.RequireAuthenticatedUser();
            });

            return options;
        }
    }
}
