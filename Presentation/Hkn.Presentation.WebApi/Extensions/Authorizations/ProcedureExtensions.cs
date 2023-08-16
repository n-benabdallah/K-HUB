using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Presentation.WebApi.Authorizations;
using Microsoft.AspNetCore.Authorization;

namespace Hkn.Presentation.WebApi.Extensions.Authorizations;

public static class ProcedureExtensions
{
    public static AuthorizationOptions AddProcedureAuthorizations(this AuthorizationOptions options)
    {
        options.AddPolicy(ProcedureEndpointPolicies.GetAll, options => options.RequireAuthenticatedUser());
        options.AddPolicy(ProcedureEndpointPolicies.Get, options => options.RequireAuthenticatedUser());
        options.AddPolicy(ProcedureEndpointPolicies.Post, options => options.RequireAuthenticatedUser());
        options.AddPolicy(ProcedureEndpointPolicies.Put, options => options.RequireAuthenticatedUser());
        options.AddPolicy(ProcedureEndpointPolicies.Delete, options => options.RequireAuthenticatedUser());

        options.AddPolicy(nameof(CreerProcedureCommand), options =>
        {
            options.RequireAuthenticatedUser();
        });

        options.AddPolicy(nameof(ListerProceduresQuery), options =>
        {
            options.RequireAuthenticatedUser();
        });

        options.AddPolicy(nameof(ObtenirProcedureQuery), options =>
        {
            options.RequireAuthenticatedUser();
        });

        options.AddPolicy(nameof(ModifierProcedureCommand), options =>
        {
            options.RequireAuthenticatedUser();
        });

        options.AddPolicy(nameof(SupprimerProcedureCommand), options =>
        {
            options.RequireAuthenticatedUser();
        });

        return options;
    }
}
