using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using MediatR;

namespace Hkn.Application.Modules.Relances.Features;
public class LancerRelanceCommand : IRequest<Relance>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<LancerRelanceCommand, Relance>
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

        public async Task<Relance> Handle(LancerRelanceCommand request, CancellationToken cancellationToken)
        {
            LiaisonRelance liaison = await _liaisonsRelancesServices.GetLiaisonRelanceIdAsync(request.Id, cancellationToken);

            Relance dto = await _relancesServices.GetRelanceIdAsync(liaison.ExterneSystemeId, cancellationToken);

            dto.Statut = RelanceStatut.EnCours;

            Relance relance = await _relancesServices
                .UpdateRelanceAsync(
                    dto,
                    cancellationToken);

            // TODO TASK : effectuer traitement selon la méthode quand on aura les sevices externes SI on est pas à la date de fin

            _ = await _context.SaveChangesAsync(cancellationToken);

            return relance;
        }
    }
}
