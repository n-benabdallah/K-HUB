using Hkn.Application.Infrastructures.Gouv.Features;
using Hkn.Presentation.WebApi.Authorizations;
using Microsoft.AspNetCore.Authorization;

namespace Hkn.Presentation.WebApi.Extensions.Authorizations;

public static class DocumentExtensions
{
    public static AuthorizationOptions AddDocumentAuthorizations(this AuthorizationOptions options)
    {
        options.AddPolicy(DocumentEndpointPolicies.Post, options => options.RequireAuthenticatedUser());

        options.AddPolicy(nameof(ObtenirAdressesParPertinenceQuery), options =>
        {
            options.RequireAuthenticatedUser();
        });

        return options;
    }
}
