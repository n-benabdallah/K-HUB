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
        private readonly ILiensRelancesService _liensRelancesServices;
        private readonly IRelancesService _relancesServices;
        private readonly IHokenDbContext _context;

        public Handler(IRelancesService relancesService, ILiensRelancesService liensRelancesService, IHokenDbContext context)
        {
            _liensRelancesServices = liensRelancesService;
            _relancesServices = relancesService;
            _context = context;
        }

        public async Task<Relance> Handle(SupprimerRelanceCommand request, CancellationToken cancellationToken)
        {
            LienRelance lienRelance = await _liensRelancesServices.GetLienRelanceIdAsync(request.Id, cancellationToken);

            Relance dto = await _relancesServices.GetRelanceIdAsync(lienRelance.ModuleId, cancellationToken);

            // TODO : service suppression LienRelance

            Relance relance = await _relancesServices
                .DeleteRelanceAsync(
                    dto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return relance;
        }
    }
}
