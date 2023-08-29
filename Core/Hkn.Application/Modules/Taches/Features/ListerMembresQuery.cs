using Hkn.Application.Modules.Procedures.Interfaces;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Application.Temporaries.Users.Interfaces;
using Hkn.Domain.Modules.Taches.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Application.Modules.Taches.Features
{
    public class ListerMembresQuery : IRequest<IEnumerable<Membre>>
    {
        private class Handler : IRequestHandler<ListerMembresQuery, IEnumerable<Membre>>
        {
            private readonly IMembresService _membresService;
            private readonly IUsersService _usersService;

            public Handler(
                IMembresService membresService,
                IUsersService usersService)
            {
                _membresService = membresService;
                _usersService = usersService;
            }

            public async Task<IEnumerable<Membre>> Handle(
                ListerMembresQuery request,
                CancellationToken cancellationToken)
            {
                IEnumerable<Membre> membres = await _membresService
                    .GetMembresAsync(cancellationToken);

                var associatedUsers = await _usersService
                    .GetUsersAsync(membres.Select(x => x.UserId), cancellationToken);

                foreach (var membre in membres)
                {
                    membre.User = associatedUsers
                        .Where(x => x.Id == membre.UserId).Single();
                }

                return membres;
            }
        }
    }
}
