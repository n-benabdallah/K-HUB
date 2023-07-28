using Hkn.Core.Authorization;
using Hkn.Presentation.WebApi.Authorizations;
using Microsoft.AspNetCore.Authorization;

namespace Hkn.Presentation.WebApi.Extensions.Authorizations
{
    public static class NoteExtensions
    {
        public static AuthorizationOptions AddNoteAuthorizations(this AuthorizationOptions options)
        {
            options.AddPolicy(NoteEndpointPolicies.GetAll, policy =>
            {
                policy.RequireAuthenticatedUser();
            });

            options.AddPolicy(NoteEndpointPolicies.Get, policy =>
            {
                policy.RequireAuthenticatedUser();
            });

            options.AddPolicy(NoteEndpointPolicies.Post, policy =>
            {
                policy.RequireAuthenticatedUser();
            });

            options.AddPolicy(NoteEndpointPolicies.Update, policy =>
            {
                policy.RequireAuthenticatedUser();
            });

            options.AddPolicy(NoteEndpointPolicies.Delete, policy =>
            {
                policy.RequireAuthenticatedUser();
            });

            options.AddPolicy(NoteResourcePolicies.Read, policy =>
            {
                policy.RequireAuthenticatedUser();
            });

            options.AddPolicy(NoteResourcePolicies.Create, policy =>
            {
                policy.RequireAuthenticatedUser();
            });

            options.AddPolicy(NoteResourcePolicies.Update, policy =>
            {
                policy.RequireAuthenticatedUser();
            });

            options.AddPolicy(NoteResourcePolicies.Delete, policy =>
            {
                policy.RequireAuthenticatedUser();
            });

            return options;
        }
    }
}
