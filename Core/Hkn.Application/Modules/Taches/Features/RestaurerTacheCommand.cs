using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using MediatR;

namespace Hkn.Application.Modules.Taches.Features;
public class RestaurerTacheCommand : IRequest<Tache>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<RestaurerTacheCommand, Tache>
    {
        private readonly ILiensTachesService _liensTachesServices;
        private readonly ITachesService _tachesServices;
        private readonly IHokenDbContext _context;

        public Handler(ITachesService tachesService, IHokenDbContext context, ILiensTachesService liensTachesServices)
        {
            _tachesServices = tachesService;
            _context = context;
            _liensTachesServices = liensTachesServices;
        }

        public async Task<Tache> Handle(RestaurerTacheCommand request, CancellationToken cancellationToken)
        {
            LienTache lienTache = await _liensTachesServices.GetLienTacheByIdAsync(request.Id, cancellationToken);

            Tache dto = await _tachesServices.GetTacheByIdAsync(lienTache.ModuleId, cancellationToken);

            Tache tache = await _tachesServices
                .RestoreTacheAsync(
                    dto.ModuleId,
                    cancellationToken);

            _ = await _liensTachesServices
                .RestoreLienTacheAsync(
                    lienTache.Id,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return tache;
        }
    }
}
