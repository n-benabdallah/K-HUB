using Hkn.Application.Infrastructures.Gouv.Features;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Core.Authorization;
using Hkn.Presentation.WebApi.Authorizations;
using Microsoft.AspNetCore.Authorization;

namespace Hkn.Presentation.WebApi.Extensions.Authorizations;

public static class AdresseExtensions
{
    public static AuthorizationOptions AddAdresseAuthorizations(this AuthorizationOptions options)
    {
        options.AddPolicy(AdresseEndpointPolicies.Get, options => options.RequireAuthenticatedUser());

        options.AddPolicy(nameof(ObtenirAdressesParPertinenceQuery), options =>
        {
            options.RequireAuthenticatedUser();
        });

        return options;
    }
}
