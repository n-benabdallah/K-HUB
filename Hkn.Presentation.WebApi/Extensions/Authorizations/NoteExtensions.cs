using Hkn.Core.Authorization;
using Hkn.Presentation.WebApi.Authorizations;
using Microsoft.AspNetCore.Authorization;

namespace Hkn.Presentation.WebApi.Extensions.Authorizations;

public static class NoteExtensions
{
    public static AuthorizationOptions AddNoteAuthorizations(this AuthorizationOptions options)
    {
        options.AddPolicy(NoteEndpointPolicies.GetAll, policy =>
        {
            _ = policy.RequireAuthenticatedUser();
        });

        options.AddPolicy(NoteEndpointPolicies.Get, policy =>
        {
            _ = policy.RequireAuthenticatedUser();
        });

        options.AddPolicy(NoteEndpointPolicies.Post, policy =>
        {
            _ = policy.RequireAuthenticatedUser();
        });

        options.AddPolicy(NoteEndpointPolicies.Update, policy =>
        {
            _ = policy.RequireAuthenticatedUser();
        });

        options.AddPolicy(NoteEndpointPolicies.Delete, policy =>
        {
            _ = policy.RequireAuthenticatedUser();
        });

        options.AddPolicy(NoteResourcePolicies.Read, policy =>
        {
            _ = policy.RequireAuthenticatedUser();
        });

        options.AddPolicy(NoteResourcePolicies.Create, policy =>
        {
            _ = policy.RequireAuthenticatedUser();
        });

        options.AddPolicy(NoteResourcePolicies.Update, policy =>
        {
            _ = policy.RequireAuthenticatedUser();
        });

        options.AddPolicy(NoteResourcePolicies.Delete, policy =>
        {
            _ = policy.RequireAuthenticatedUser();
        });

        return options;
    }
}
