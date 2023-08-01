using Hkn.Core.Authorization;
using Hkn.Presentation.WebApi.Authorizations;
using Microsoft.AspNetCore.Authorization;

namespace Hkn.Presentation.WebApi.Extensions.Authorizations;

public static class ProjetExtensions
{
    public static AuthorizationOptions AddProjetAuthorizations(this AuthorizationOptions options)
    {
        options.AddPolicy(ProjetEndpointPolicies.GetAll, policy =>
        {
            _ = policy.RequireAuthenticatedUser();
        });

        options.AddPolicy(ProjetEndpointPolicies.Get, policy =>
        {
            _ = policy.RequireAuthenticatedUser();
        });

        options.AddPolicy(ProjetEndpointPolicies.Post, policy =>
        {
            _ = policy.RequireAuthenticatedUser();
        });

        options.AddPolicy(ProjetEndpointPolicies.Update, policy =>
        {
            _ = policy.RequireAuthenticatedUser();
        });

        options.AddPolicy(ProjetEndpointPolicies.Delete, policy =>
        {
            _ = policy.RequireAuthenticatedUser();
        });

        options.AddPolicy(ProjetResourcePolicies.Read, policy =>
        {
            _ = policy.RequireAuthenticatedUser();
        });

        options.AddPolicy(ProjetResourcePolicies.Create, policy =>
        {
            _ = policy.RequireAuthenticatedUser();
        });

        options.AddPolicy(ProjetResourcePolicies.Update, policy =>
        {
            _ = policy.RequireAuthenticatedUser();
            _ = policy.RequireAssertion(x => true);
        });

        options.AddPolicy(ProjetResourcePolicies.Delete, policy =>
        {
            _ = policy.RequireAuthenticatedUser();
        });

        return options;
    }
}
