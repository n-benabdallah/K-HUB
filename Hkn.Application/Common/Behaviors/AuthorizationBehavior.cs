using Hkn.Application.Common.Abstractions;
using Hkn.Core.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Application.Common.Behaviors
{
    public class AuthorizationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> 
        where TRequest : notnull
    {
        private readonly ILogger<AuthorizationBehavior<TRequest, TResponse>> _logger;
        private readonly IAuthorizationService _authorizationService;

        public AuthorizationBehavior(
            ILogger<AuthorizationBehavior<TRequest, TResponse>> logger,
            IAuthorizationService authorizationService)
        {
            _logger = logger;
            _authorizationService = authorizationService;
        }

        public async Task<TResponse> Handle(TRequest request, 
            RequestHandlerDelegate<TResponse> next, 
            CancellationToken cancellationToken)
        {
            if (request is IClaimsPrincipal principal)
            {
                var result = await _authorizationService
                    .AuthorizeAsync(principal.Principal, request, request.GetType().Name);

                if (!result.Succeeded)
                    throw new UnauthorizedActionAccessException(result.Failure);

                return await next();
            }

            throw new UnauthorizedAccessException();
        }
    }
}
