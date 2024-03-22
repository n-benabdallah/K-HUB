using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using MediatR;

namespace Hkn.Application.Modules.Relances.Features;
public class SupprimerRelanceCommand : IRequest<Relance>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<SupprimerRelanceCommand, Relance>
    {
        private readonly ILiaisonsRelancesService _liaisonsRelancesServices;
        private readonly IRelancesService _relancesServices;
        private readonly IHokenDbContext _context;

        public Handler(IRelancesService relancesService, ILiaisonsRelancesService liaisonsRelancesService, IHokenDbContext context)
        {
            _liaisonsRelancesServices = liaisonsRelancesService;
            _relancesServices = relancesService;
            _context = context;
        }

        public async Task<Relance> Handle(SupprimerRelanceCommand request, CancellationToken cancellationToken)
        {
            LiaisonRelance liaisonRelance = await _liaisonsRelancesServices.GetLiaisonRelanceIdAsync(request.Id, cancellationToken);

            Relance dto = await _relancesServices.GetRelanceIdAsync(liaisonRelance.ExterneSystemeId, cancellationToken);

            Relance relance = await _relancesServices
                .DeleteRelanceAsync(
                    dto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return relance;
        }
    }
}
