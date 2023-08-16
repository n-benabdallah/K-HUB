using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Core.Authorization;
using Hkn.Presentation.WebApi.Authorizations;
using Microsoft.AspNetCore.Authorization;

namespace Hkn.Presentation.WebApi.Extensions.Authorizations;

public static class NoteExtensions
{
    public static AuthorizationOptions AddNoteAuthorizations(this AuthorizationOptions options)
    {
        options.AddPolicy(NoteEndpointPolicies.GetAll, options => options.RequireAuthenticatedUser());
        options.AddPolicy(NoteEndpointPolicies.Get, options => options.RequireAuthenticatedUser());
        options.AddPolicy(NoteEndpointPolicies.Post, options => options.RequireAuthenticatedUser());
        options.AddPolicy(NoteEndpointPolicies.Put, options => options.RequireAuthenticatedUser());
        options.AddPolicy(NoteEndpointPolicies.Delete, options => options.RequireAuthenticatedUser());

        options.AddPolicy(nameof(CreerNoteCommand), options =>
        {
            options.RequireAuthenticatedUser();
        });

        options.AddPolicy(nameof(ListerNotesQuery), options =>
        {
            options.RequireAuthenticatedUser();
        });

        options.AddPolicy(nameof(ObtenirNoteQuery), options =>
        {
            options.RequireAuthenticatedUser();
        });

        options.AddPolicy(nameof(ModifierNoteCommand), options =>
        {
            options.RequireAuthenticatedUser();
        });

        options.AddPolicy(nameof(SupprimerNoteCommand), options =>
        {
            options.RequireAuthenticatedUser();
        });

        return options;
    }
}
