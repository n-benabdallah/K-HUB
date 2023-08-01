using Hkn.Application.Temporaries.Projets.Models;
using Hkn.Application.Temporaries.Users.Interfaces;
using MediatR;
using System.Security.Claims;

namespace Hkn.Application.Temporaries.Users.Features;

public class ObtenirUtilisateurQuery : IRequest<User>
{
    public required ClaimsPrincipal Principal { get; set; }

    private class Handler : IRequestHandler<ObtenirUtilisateurQuery, User>
    {
        private readonly IUsersService _usersService;

        public Handler(IUsersService usersService)
        {
            _usersService = usersService;
        }

        public async Task<User> Handle(ObtenirUtilisateurQuery request, CancellationToken cancellationToken)
        {
            Claim? claim = request.Principal.FindFirst(ClaimTypes.Email);

            User user = await _usersService.GetUserAsync(request.Principal, claim!.Value, cancellationToken);

            return user;
        }
    }
}
