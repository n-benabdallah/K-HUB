using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using MediatR;

namespace Hkn.Application.Modules.Taches.Features;
public class ModifierTacheCommand : IRequest<Tache>
{
    public required Tache Tache { get; set; }

    private class Handler : IRequestHandler<ModifierTacheCommand, Tache>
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

        public async Task<Tache> Handle(ModifierTacheCommand request, CancellationToken cancellationToken)
        {
            // TODO : revoir comment gérer les id empty
            if (request.Tache.Id == Guid.Empty || request.Tache.ModuleId == Guid.Empty)
            {
                throw new ArgumentException("La tâche doit avoir un Id et un ModuleId.");
            }

            _ = await _liensTachesServices.GetLienTacheIdAsync(request.Tache.Id, cancellationToken);

            Tache dto = request.Tache;

            Tache tache = await _tachesServices
                .UpdateTacheAsync(
                    dto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return tache;
        }
    }
}
