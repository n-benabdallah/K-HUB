using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using MediatR;

namespace Hkn.Application.Modules.Relances.Features;
public class AnnulerRelanceCommand : IRequest<Relance>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<AnnulerRelanceCommand, Relance>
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

        public async Task<Relance> Handle(AnnulerRelanceCommand request, CancellationToken cancellationToken)
        {
            LienRelance lien = await _liensRelancesServices.GetLienRelanceByIdAsync(request.Id, cancellationToken);

            Relance dto = await _relancesServices.GetRelanceByIdAsync(lien.ModuleId, cancellationToken);

            if (dto.Statut == RelanceStatut.EnCours)
            {
                throw new Exception("On ne peut pas annuler une relance qui a commencé. Il faut la terminer.");
            }

            dto.Statut = RelanceStatut.Annule;

            Relance relance = await _relancesServices
                .UpdateRelanceAsync(
                    dto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return relance;
        }
    }
}
