using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using MediatR;

namespace Hkn.Application.Modules.Relances.Features;
public class RecupererRelanceParIdQuery : IRequest<LienRelance>
{
    public required Guid Id { get; set; }

    public class Handler : IRequestHandler<RecupererRelanceParIdQuery, LienRelance>
    {
        private readonly ILiensRelancesService _liensRelancesServices;
        private readonly IRelancesService _relancesServices;

        public Handler(ILiensRelancesService liensNotesService, IRelancesService notesServices)
        {
            _liensRelancesServices = liensNotesService;
            _relancesServices = notesServices;
        }

        public async Task<LienRelance> Handle(RecupererRelanceParIdQuery request, CancellationToken cancellationToken)
        {
            LienRelance lien = await _liensRelancesServices.GetLienRelanceByIdAsync(request.Id, cancellationToken);

            lien.Relance = await _relancesServices.GetRelanceByIdAsync(lien.ModuleId, cancellationToken);

            return lien;
        }
    }
}
