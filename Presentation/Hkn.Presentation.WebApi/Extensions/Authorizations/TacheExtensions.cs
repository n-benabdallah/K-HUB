using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Presentation.WebApi.Authorizations;
using Microsoft.AspNetCore.Authorization;

namespace Hkn.Presentation.WebApi.Extensions.Authorizations;

public static class TacheExtensions
{
    public static AuthorizationOptions AddTacheAuthorizations(this AuthorizationOptions options)
    {
        options.AddPolicy(TacheEndpointPolicies.GetAll, options => options.RequireAuthenticatedUser());
        options.AddPolicy(TacheEndpointPolicies.Get, options => options.RequireAuthenticatedUser());
        options.AddPolicy(TacheEndpointPolicies.Post, options => options.RequireAuthenticatedUser());
        options.AddPolicy(TacheEndpointPolicies.Put, options => options.RequireAuthenticatedUser());
        options.AddPolicy(TacheEndpointPolicies.Delete, options => options.RequireAuthenticatedUser());

        options.AddPolicy(nameof(CreerTacheCommand), options =>
        {
            options.RequireAuthenticatedUser();
        });

        options.AddPolicy(nameof(ListerTachesQuery), options =>
        {
            options.RequireAuthenticatedUser();
        });

        options.AddPolicy(nameof(ObtenirTacheQuery), options =>
        {
            options.RequireAuthenticatedUser();
        });



        options.AddPolicy(nameof(ModifierTacheCommand), options =>
        {
            options.RequireAuthenticatedUser();
        });

        options.AddPolicy(nameof(SupprimerTacheCommand), options =>
        {
            options.RequireAuthenticatedUser();
        });

        options.AddPolicy(nameof(ListerMembresQuery), options =>
        {
            options.RequireAuthenticatedUser();
        });

        return options;
    }
}
