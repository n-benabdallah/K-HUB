using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using MediatR;

namespace Hkn.Application.Modules.Taches.Features;
public class RecupererTacheIdQuery : IRequest<Tache>
{
    public required Guid Id { get; set; }

    public class Handler : IRequestHandler<RecupererTacheIdQuery, Tache>
    {
        private readonly ITachesService _tachesServices;

        public Handler(ITachesService tachesService)
        {
            _tachesServices = tachesService;
        }

        public async Task<Tache> Handle(RecupererTacheIdQuery request, CancellationToken cancellationToken)
        {
            Tache tache = await _tachesServices.GetTacheIdAsync(request.Id, cancellationToken);

            return tache;
        }
    }
}
