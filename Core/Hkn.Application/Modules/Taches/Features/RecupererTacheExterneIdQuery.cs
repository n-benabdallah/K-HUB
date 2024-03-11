using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using MediatR;

namespace Hkn.Application.Modules.Taches.Features;
public class RecupererTacheExterneIdQuery : IRequest<Tache>
{
    public Guid ExterneId { get; set; }

    public class Handler : IRequestHandler<RecupererTacheExterneIdQuery, Tache>
    {
        private readonly ITachesService _tachesServices;

        public Handler(ITachesService tachesService)
        {
            _tachesServices = tachesService;
        }

        public async Task<Tache> Handle(RecupererTacheExterneIdQuery request, CancellationToken cancellationToken)
        {
            Tache tache = await _tachesServices.GetTacheExterneIdAsync(request.ExterneId, cancellationToken);

            return tache;
        }
    }
}
