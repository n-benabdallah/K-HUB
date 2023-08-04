using Hkn.Core.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Hkn.Application.Common.Behaviors
{
    public class AuthorizationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> 
        where TRequest : notnull
    {
        private readonly ILogger<AuthorizationBehavior<TRequest, TResponse>> _logger;
        private readonly IAuthorizationService _authorizationService;

        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthorizationBehavior(
            ILogger<AuthorizationBehavior<TRequest, TResponse>> logger,
            IAuthorizationService authorizationService,
            IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            _authorizationService = authorizationService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<TResponse> Handle(TRequest request, 
            RequestHandlerDelegate<TResponse> next, 
            CancellationToken cancellationToken)
        {
            var result = await _authorizationService
                .AuthorizeAsync(_httpContextAccessor.HttpContext.User, request, request.GetType().Name);

            if (!result.Succeeded)
                throw new UnauthorizedActionAccessException(result.Failure);

            return await next();
        }
    }
}
