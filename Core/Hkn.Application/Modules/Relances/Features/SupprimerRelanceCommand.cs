using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using MediatR;

namespace Hkn.Application.Modules.Relances.Features;
public class SupprimerRelanceCommand : IRequest<Relance>
{
    public required Guid Id { get; set; }
    public Guid SuppressionToken { get; set; } = Guid.NewGuid();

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
            LienRelance dtoLienRelance = await _liensRelancesServices.GetLienRelanceByIdAsync(request.Id, cancellationToken);

            Relance dtoRelance = await _relancesServices.GetRelanceByIdAsync(dtoLienRelance.ModuleId, cancellationToken);

            Relance relance = await _relancesServices
                .DeleteRelanceAsync(
                    dtoRelance.ModuleId,
                    cancellationToken);

            _ = await _liensRelancesServices
                .DeleteLienRelanceAsync(
                    dtoLienRelance.Id,
                    request.SuppressionToken,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return relance;
        }
    }
}
