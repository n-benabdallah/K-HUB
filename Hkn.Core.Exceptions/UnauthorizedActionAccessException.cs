using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
