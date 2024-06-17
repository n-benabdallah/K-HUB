using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using MediatR;

namespace Hkn.Application.Modules.Relances.Features;
public class TerminerRelanceCommand : IRequest<Relance>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<TerminerRelanceCommand, Relance>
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

        public async Task<Relance> Handle(TerminerRelanceCommand request, CancellationToken cancellationToken)
        {
            LienRelance lien = await _liensRelancesServices.GetLienRelanceByIdAsync(request.Id, cancellationToken);

            Relance dto = await _relancesServices.GetRelanceByIdAsync(lien.ModuleId, cancellationToken);

            if (dto.Statut is RelanceStatut.Cree or RelanceStatut.Prevu)
            {
                throw new Exception("On ne peut pas terminer une relance qui n'a pas commencé. Il faut l'annuler.");

            }

            dto.Statut = RelanceStatut.Termine;

            Relance relance = await _relancesServices
                .UpdateRelanceAsync(
                    dto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return relance;
        }
    }
}
