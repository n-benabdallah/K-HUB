using Hkn.Module.Notes.Models;
using Hkn.Module.Notes.Services;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Application.Mediators.Users
{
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

                var user = await _usersService.GetUserAsync(request.Principal, claim!.Value, cancellationToken);

                return user;
            }
        }
    }
}
