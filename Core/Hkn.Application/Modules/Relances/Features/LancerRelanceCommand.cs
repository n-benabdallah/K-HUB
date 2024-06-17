using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using MediatR;
using System.Diagnostics.Metrics;

namespace Hkn.Application.Modules.Relances.Features;
public class LancerRelanceCommand : IRequest<Relance>
{
    public required Guid ModuleId { get; set; }

    private class Handler : IRequestHandler<LancerRelanceCommand, Relance>
    {
        private readonly IRelancesService _relancesServices;
        private readonly ILiensRelancesService _liensRelancesServices;
        private readonly IHokenDbContext _context;
        private readonly IMediator _mediator;

        public Handler(IRelancesService relancesService, IHokenDbContext context, ILiensRelancesService liensRelancesServices, IMediator mediator)
        {
            _relancesServices = relancesService;
            _liensRelancesServices = liensRelancesServices;
            _context = context;
            _mediator = mediator;
        }

        public async Task<Relance> Handle(LancerRelanceCommand request, CancellationToken cancellationToken)
        {
            LienRelance lien = await _liensRelancesServices.GetLienRelanceByExterneIdAsync(request.ModuleId, cancellationToken);

            Relance dto = await _relancesServices.GetRelanceByIdAsync(lien.ModuleId, cancellationToken);

            // test avant éxecution
            if (dto == null)
            {
                throw new Exception("Cette relance n'existe pas");
            }

            if (dto.Statut is RelanceStatut.Annule or RelanceStatut.Termine)
            {
                throw new Exception("Cette relance ne peut pas être exécutée");
            }

            try
            {
                // exécution
                Relance relance = await _relancesServices
                .ExecuteRelanceAsync(
                    dto,
                    cancellationToken);

                // succes relance
                relance = await _relancesServices
                    .FollowingSuccessfulExecutionAsync(
                        relance,
                        cancellationToken);

                _ = await _context.SaveChangesAsync(cancellationToken);

                return relance;
            }
            catch (Exception ex)
            {
                _ = await _relancesServices.FollowingFailureExecutionAsync(
                    dto, 
                    cancellationToken);

                _ = await _context.SaveChangesAsync(cancellationToken);

                throw new Exception(ex.Message);
            }
        }
    }
}
