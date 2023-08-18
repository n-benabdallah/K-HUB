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

namespace Hkn.Application.Temporaries.Users.Features;

public class ModifieAffectationTacheCommand : IRequest<Tache>
{
    public Guid TacheId { get; set; }

    public Guid UserId { get; set; }

    private class Handler : IRequestHandler<ModifieAffectationTacheCommand, Tache>
    {
        private readonly IHokenDbContext _context;
        private readonly ITachesService _tachesService;

        public Handler(
            IHokenDbContext context,
            ITachesService tachesService)
        {
            _context = context;
            _tachesService = tachesService;
        }

        public async Task<Tache> Handle(ModifieAffectationTacheCommand request, CancellationToken cancellationToken)
        {
            Tache tache = await _tachesService.GetTacheAsync(request.TacheId, cancellationToken);

            if (request.UserId.Equals(Guid.Empty))
                tache.AffectationUtilisateurId = null;
            else
                tache.AffectationUtilisateurId = request.UserId;

            tache = await _tachesService.UpdateTacheAsync(tache, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return tache;
        }
    }
}

