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
        private readonly IHangfireService _hangfireService;
        private readonly IHokenDbContext _context;

        public Handler(IRelancesService relancesService, ILiensRelancesService liensRelancesService, IHokenDbContext context, IHangfireService hangfireService)
        {
            _liensRelancesServices = liensRelancesService;
            _relancesServices = relancesService;
            _context = context;
            _hangfireService = hangfireService;
        }

        public async Task<Relance> Handle(SupprimerRelanceCommand request, CancellationToken cancellationToken)
        {
            LienRelance dtoLienRelance = await _liensRelancesServices.GetLienRelanceIdAsync(request.Id, cancellationToken);

            Relance dtoRelance = await _relancesServices.GetRelanceIdAsync(dtoLienRelance.ModuleId, cancellationToken);

            // TODO : service suppression LienRelance

            Relance relance = await _relancesServices
                .DeleteRelanceAsync(
                    dtoRelance,
                    cancellationToken);

            _ = await _liensRelancesServices
                .DeleteLienRelanceAsync(
                    dtoLienRelance,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return relance;
        }
    }
}
