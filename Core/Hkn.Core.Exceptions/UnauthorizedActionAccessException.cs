using Microsoft.AspNetCore.Authorization;

namespace Hkn.Core.Exceptions
{
    public class UnauthorizedActionAccessException : Exception
    {
        public AuthorizationFailure? AuthorizationFailure { get; init; }

        public UnauthorizedActionAccessException(AuthorizationFailure? authorizationFailure)
        {
            AuthorizationFailure = authorizationFailure;
        }
    }
}
