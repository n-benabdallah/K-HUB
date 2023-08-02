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
