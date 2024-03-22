using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using MediatR;

namespace Hkn.Application.Modules.Relances.Features;
public class AutomatiserRelanceCommand : IRequest<Relance>
{
    public required Guid Id { get; set; }
    public required bool Automatiser { get; set; }
    public DateTimeOffset? DebutDate { get; set; }

    private class Handler : IRequestHandler<AutomatiserRelanceCommand, Relance>
    {
        private readonly IRelancesService _relancesServices;
        private readonly ILiaisonsRelancesService _liaisonsRelancesServices;
        private readonly IHokenDbContext _context;

        public Handler(IRelancesService relancesService, IHokenDbContext context, ILiaisonsRelancesService liaisonsRelancesServices)
        {
            _relancesServices = relancesService;
            _liaisonsRelancesServices = liaisonsRelancesServices;
            _context = context;
        }

        public async Task<Relance> Handle(AutomatiserRelanceCommand request, CancellationToken cancellationToken)
        {
            LiaisonRelance liaison = await _liaisonsRelancesServices.GetLiaisonRelanceIdAsync(request.Id, cancellationToken);

            Relance dto = await _relancesServices.GetRelanceIdAsync(liaison.ExterneSystemeId, cancellationToken);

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
