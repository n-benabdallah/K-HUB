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
                policy.RequireAssertion(x => true);
            });

            options.AddPolicy(ProjetEndpointPolicies.Get, policy =>
            {
                policy.RequireAssertion(x => true);
            });

            options.AddPolicy(ProjetEndpointPolicies.Post, policy =>
            {
                policy.RequireAssertion(x => true);
            });

            options.AddPolicy(ProjetEndpointPolicies.Update, policy =>
            {
                policy.RequireAssertion(x => true);
            });

            options.AddPolicy(ProjetEndpointPolicies.Delete, policy =>
            {
                policy.RequireAssertion(x => true);
            });

            options.AddPolicy(ProjetResourcePolicies.Read, policy =>
            {
                policy.RequireAssertion(x => true);
            });

            options.AddPolicy(ProjetResourcePolicies.Create, policy =>
            {
                policy.RequireAssertion(x => true);
            });

            options.AddPolicy(ProjetResourcePolicies.Update, policy =>
            {
                policy.RequireAssertion(x => true);
            });

            options.AddPolicy(ProjetResourcePolicies.Delete, policy =>
            {
                policy.RequireAssertion(x => true);
            });

            return options;
        }
    }
}
