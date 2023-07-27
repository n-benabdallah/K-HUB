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
                policy.RequireAssertion(x => true);
            });

            options.AddPolicy(NoteEndpointPolicies.Get, policy =>
            {
                policy.RequireAssertion(x => true);
            });

            options.AddPolicy(NoteEndpointPolicies.Post, policy =>
            {
                policy.RequireAssertion(x => true);
            });

            options.AddPolicy(NoteEndpointPolicies.Update, policy =>
            {
                policy.RequireAssertion(x => true);
            });

            options.AddPolicy(NoteEndpointPolicies.Delete, policy =>
            {
                policy.RequireAssertion(x => true);
            });

            options.AddPolicy(NoteResourcePolicies.Read, policy =>
            {
                policy.RequireAssertion(x => true);
            });

            options.AddPolicy(NoteResourcePolicies.Create, policy =>
            {
                policy.RequireAssertion(x => true);
            });

            options.AddPolicy(NoteResourcePolicies.Update, policy =>
            {
                policy.RequireAssertion(x => true);
            });

            options.AddPolicy(NoteResourcePolicies.Delete, policy =>
            {
                policy.RequireAssertion(x => true);
            });

            return options;
        }
    }
}
