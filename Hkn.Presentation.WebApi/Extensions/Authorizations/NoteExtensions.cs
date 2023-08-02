using Hkn.Application.Modules.Notes.Features;
using Hkn.Core.Authorization;
using Hkn.Presentation.WebApi.Authorizations;
using Microsoft.AspNetCore.Authorization;

namespace Hkn.Presentation.WebApi.Extensions.Authorizations;

public static class NoteExtensions
{
    public static AuthorizationOptions AddNoteAuthorizations(this AuthorizationOptions options)
    {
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

        return options;
    }
}
