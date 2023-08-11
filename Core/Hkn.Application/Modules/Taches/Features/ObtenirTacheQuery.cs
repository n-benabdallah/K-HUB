using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Application.Modules.Taches.Features;

public class ObtenirTacheQuery : IRequest<Tache>
{
    public required Guid TacheId { get; set; }

    private class Handler : IRequestHandler<ObtenirTacheQuery, Tache>
    {
        private readonly ITachesService _tachesService;

        public Handler(ITachesService tachesService)
        {
            _tachesService = tachesService;
        }

        public async Task<Tache> Handle(ObtenirTacheQuery request, CancellationToken cancellationToken)
        {
            Tache tache = await _tachesService
                .GetTacheAsync(request.TacheId, cancellationToken);

            return tache;
        }
    }
}
