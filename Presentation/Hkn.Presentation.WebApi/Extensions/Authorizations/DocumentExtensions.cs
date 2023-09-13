using Hkn.Application.Infrastructures.Gouv.Features;
using Hkn.Application.Modules.Documents.Features;
using Hkn.Presentation.WebApi.Authorizations;
using Microsoft.AspNetCore.Authorization;

namespace Hkn.Presentation.WebApi.Extensions.Authorizations;

public static class DocumentExtensions
{
    public static AuthorizationOptions AddDocumentAuthorizations(this AuthorizationOptions options)
    {
        options.AddPolicy(DocumentEndpointPolicies.GetAll, options =>
        options.RequireAssertion(x => true));

        options.AddPolicy(DocumentEndpointPolicies.Get, options =>
        options.RequireAssertion(x => true));

        options.AddPolicy(DocumentEndpointPolicies.Post, options => 
        options.RequireAssertion(x => true));

        options.AddPolicy(nameof(ListerDocumentsQuery), options =>
        {
            options.RequireAssertion(x => true);
        });

        options.AddPolicy(nameof(ObtenirDocumentPdfCommand), options =>
        {
            options.RequireAssertion(x => true);
        });

        options.AddPolicy(nameof(CreerDocumentCommand), options =>
        {
            options.RequireAssertion(x => true);
        });

        return options;
    }
}
