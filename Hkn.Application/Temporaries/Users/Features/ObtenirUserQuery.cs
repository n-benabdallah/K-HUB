using Hkn.Application.Temporaries.Projets.Models;
using Hkn.Application.Temporaries.Users.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Hkn.Application.Temporaries.Users.Features;

public class ObtenirUserQuery : IRequest<User>
{
    private class Handler : IRequestHandler<ObtenirUserQuery, User>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUsersService _usersService;

        public Handler(
            IHttpContextAccessor httpContextAccessor,
            IUsersService usersService)
        {
            _httpContextAccessor = httpContextAccessor;
            _usersService = usersService;
        }

        public async Task<User> Handle(ObtenirUserQuery request, CancellationToken cancellationToken)
        {
            Claim? claim = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.Email);

            User user = await _usersService
                .GetUserAsync(
                    claim!.Value,
                    cancellationToken);

            return user;
        }
    }
}
