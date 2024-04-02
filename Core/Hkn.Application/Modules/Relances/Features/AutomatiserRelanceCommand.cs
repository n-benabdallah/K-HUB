using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using MediatR;

namespace Hkn.Application.Modules.Relances.Features;
// TODO : à supprimer
public class AutomatiserRelanceCommand : IRequest<Relance>
{
    public required Guid Id { get; set; }
    public required bool Automatiser { get; set; }
    public DateTimeOffset? DebutDate { get; set; }

    private class Handler : IRequestHandler<AutomatiserRelanceCommand, Relance>
    {
        private readonly IRelancesService _relancesServices;
        private readonly ILiensRelancesService _liensRelancesServices;
        private readonly IHokenDbContext _context;

        public Handler(IRelancesService relancesService, IHokenDbContext context, ILiensRelancesService liensRelancesServices)
        {
            _relancesServices = relancesService;
            _liensRelancesServices = liensRelancesServices;
            _context = context;
        }

        public async Task<Relance> Handle(AutomatiserRelanceCommand request, CancellationToken cancellationToken)
        {
            LienRelance lien = await _liensRelancesServices.GetLienRelanceIdAsync(request.Id, cancellationToken);

            Relance dto = await _relancesServices.GetRelanceIdAsync(lien.ModuleId, cancellationToken);

            dto.EstAutomatique = request.Automatiser;

            if (request.DebutDate != null)
            {
                dto.DebutDate  = request.DebutDate;
            }

            Relance relance = await _relancesServices
                .UpdateRelanceAsync(
                    dto,
                    cancellationToken);

            // TODO TASK : effectuer traitement si la date de début est maintenant ?

            _ = await _context.SaveChangesAsync(cancellationToken);

            return relance;
        }
    }
}
