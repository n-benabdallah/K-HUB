using Hkn.Application.Common;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Application.Temporaries.Projets.Models;
using Hkn.Application.Temporaries.Users.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Application.Modules.Taches.Features;


public class ModifierTacheCommand : IRequest<Tache>
{
    public required Tache Tache { get; set; }

    private class Handler : IRequestHandler<ModifierTacheCommand, Tache>
    {
        private readonly ITachesService _tachesServices;
        private readonly IUsersService _usersService;
        private readonly IHokenDbContext _context;

        public Handler(
            ITachesService tachesServices,
            IUsersService usersService,
            IHokenDbContext context)
        {
            _tachesServices = tachesServices;
            _usersService = usersService;
            _context = context;
        }

        public async Task<Tache> Handle(
            ModifierTacheCommand request,
            CancellationToken cancellationToken)
        {
            Tache tache = await _tachesServices.UpdateTacheAsync(request.Tache, cancellationToken);
            _ = await _context.SaveChangesAsync(cancellationToken);

            return tache;
        }
    }
}