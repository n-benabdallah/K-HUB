using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using MediatR;

namespace Hkn.Application.Modules.Relances.Features;
public class RecupererRelanceIdQuery : IRequest<LienRelance>
{
    public required Guid Id { get; set; }

    public class Handler : IRequestHandler<RecupererRelanceIdQuery, LienRelance>
    {
        private readonly ILiensRelancesService _liensRelancesServices;
        private readonly IRelancesService _relancesServices;

        public Handler(ILiensRelancesService liensNotesService, IRelancesService notesServices)
        {
            _liensRelancesServices = liensNotesService;
            _relancesServices = notesServices;
        }

        public async Task<LienRelance> Handle(RecupererRelanceIdQuery request, CancellationToken cancellationToken)
        {
            LienRelance lien = await _liensRelancesServices.GetLienRelanceIdAsync(request.Id, cancellationToken);

            lien.Relance = await _relancesServices.GetRelanceIdAsync(lien.ModuleId, cancellationToken);

            return lien;
        }
    }
}
