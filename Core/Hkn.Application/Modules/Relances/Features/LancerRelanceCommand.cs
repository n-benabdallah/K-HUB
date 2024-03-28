using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using MediatR;
using System.Diagnostics.Metrics;

namespace Hkn.Application.Modules.Relances.Features;
public class LancerRelanceCommand : IRequest<Relance>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<LancerRelanceCommand, Relance>
    {
        private readonly IRelancesService _relancesServices;
        private readonly ILiaisonsRelancesService _liaisonsRelancesServices;
        private readonly IHokenDbContext _context;
        private readonly IMediator _mediator;

        public Handler(IRelancesService relancesService, IHokenDbContext context, ILiaisonsRelancesService liaisonsRelancesServices, IMediator mediator)
        {
            _relancesServices = relancesService;
            _liaisonsRelancesServices = liaisonsRelancesServices;
            _context = context;
            _mediator = mediator;
        }

        public async Task<Relance> Handle(LancerRelanceCommand request, CancellationToken cancellationToken)
        {
            LiaisonRelance liaison = await _liaisonsRelancesServices.GetLiaisonRelanceIdAsync(request.Id, cancellationToken);

            Relance dto = await _relancesServices.GetRelanceIdAsync(liaison.ExterneSystemeId, cancellationToken);

            // test avant éxecution
            if (dto == null)
            {
                throw new Exception("Cette relance n'existe pas");
            }

            if (dto.Statut is RelanceStatut.Annule or RelanceStatut.Termine)
            {
                throw new Exception("Cette relance ne peut pas être exécutée");
            }

            // exécution
                // si unique
                // faire action
            Relance relance = await _relancesServices
                .ExecuteRelanceAsync(
                    dto,
                    cancellationToken);

            // succes relance
            relance = await _relancesServices
                .FollowingSuccessfulExecutionAsync(
                    relance,
                    cancellationToken);

            // si récurrent
            // idem unique
            // création d'une nouvelle relance

            // test après éxecution

            _ = await _context.SaveChangesAsync(cancellationToken);

            return relance;
        }
    }
}
