using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using MediatR;

namespace Hkn.Application.Modules.Taches.Features;
public class SupprimerTacheCommand : IRequest<Tache>
{
    public required Guid Id { get; set; }
    public Guid SuppressionToken { get; set; } = Guid.NewGuid();

    private class Handler : IRequestHandler<SupprimerTacheCommand, Tache>
    {
        private readonly ITachesService _tachesServices;
        private readonly ILiensTachesService _liensTachesServices;
        private readonly IHokenDbContext _context;

        public Handler(ITachesService tachesService, ILiensTachesService liensTachesService, IHokenDbContext context)
        {
            _tachesServices = tachesService;
            _liensTachesServices = liensTachesService;
            _context = context;
    }

        public async Task<Tache> Handle(SupprimerTacheCommand request, CancellationToken cancellationToken)
        {
            LienTache lienTache = await _liensTachesServices.GetLienTacheByIdAsync(request.Id, cancellationToken);

            Tache dto = await _tachesServices.GetTacheByIdAsync(lienTache.ModuleId, cancellationToken);

            Tache tache = await _tachesServices
                .DeleteTacheAsync(
                    dto.ModuleId,
                    cancellationToken);

            _ = await _liensTachesServices
                .DeleteLienTacheAsync(
                    lienTache.Id,
                    request.SuppressionToken,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return tache;
        }
    }
}
