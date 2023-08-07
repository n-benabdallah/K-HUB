using Hkn.Application.Temporaries.Projets.Features;
using Hkn.Application.Temporaries.Users.Features;
using Hkn.Presentation.WebApi.Authorizations;
using Microsoft.AspNetCore.Authorization;

namespace Hkn.Presentation.WebApi.Extensions.Authorizations
{
    public static class UserExtensions
    {
        public static AuthorizationOptions AddUserAuthorizations(this AuthorizationOptions options)
        {
            options.AddPolicy(nameof(ObtenirUserQuery), options =>
            {
                options.RequireAuthenticatedUser();
            });

            return options;
        }
    }
}
