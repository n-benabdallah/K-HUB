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
        private readonly ILiaisonsRelancesService _liaisonsRelancesServices;
        private readonly IHokenDbContext _context;

        public Handler(IRelancesService relancesService, IHokenDbContext context, ILiaisonsRelancesService liaisonsRelancesServices)
        {
            _relancesServices = relancesService;
            _liaisonsRelancesServices = liaisonsRelancesServices;
            _context = context;
        }

        public async Task<Relance> Handle(TerminerRelanceCommand request, CancellationToken cancellationToken)
        {
            LiaisonRelance liaison = await _liaisonsRelancesServices.GetLiaisonRelanceIdAsync(request.Id, cancellationToken);

            Relance dto = await _relancesServices.GetRelanceIdAsync(liaison.ExterneSystemeId, cancellationToken);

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
