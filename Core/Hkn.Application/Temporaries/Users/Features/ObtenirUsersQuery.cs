using Hkn.Application.Temporaries.Projets.Models;
using Hkn.Application.Temporaries.Users.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Hkn.Application.Temporaries.Users.Features;

public class ObtenirUsersQuery : IRequest<IEnumerable<User>>
{
    private class Handler : IRequestHandler<ObtenirUsersQuery, IEnumerable<User>>
    {
        private readonly IUsersService _usersService;

        public Handler(
            IUsersService usersService)
        {
            _usersService = usersService;
        }

        public async Task<IEnumerable<User>> Handle(ObtenirUsersQuery request, CancellationToken cancellationToken)
        {
            IEnumerable<User> users = await _usersService
                .GetUsersAsync(cancellationToken);

            return users;
        }
    }
}
