using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Temporaries.Projets.Features;
using Hkn.Core.Authorization;
using Hkn.Presentation.WebApi.Authorizations;
using Microsoft.AspNetCore.Authorization;

namespace Hkn.Presentation.WebApi.Extensions.Authorizations;

public static class ProjetExtensions
{
    public static AuthorizationOptions AddProjetAuthorizations(this AuthorizationOptions options)
    {
        options.AddPolicy(ProjetEndpointPolicies.GetAll, options => options.RequireAssertion(x => true));
        options.AddPolicy(ProjetEndpointPolicies.Get, options => options.RequireAuthenticatedUser());
        options.AddPolicy(ProjetEndpointPolicies.Post, options => options.RequireAuthenticatedUser());
        options.AddPolicy(ProjetEndpointPolicies.Update, options => options.RequireAuthenticatedUser());
        options.AddPolicy(ProjetEndpointPolicies.Delete, options => options.RequireAuthenticatedUser());

        options.AddPolicy(nameof(ListerProjetNotesQuery), options =>
        {
            options.RequireAuthenticatedUser();
        });

        options.AddPolicy(nameof(ListerProjetsQuery), options =>
        {
            options.RequireAuthenticatedUser();
        });

        options.AddPolicy(nameof(ObtenirProjetQuery), options =>
        {
            options.RequireAuthenticatedUser();
        });

        return options;
    }
}
