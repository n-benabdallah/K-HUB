using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Taches.Enums;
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
        private readonly ILiaisonsTachesService _liaisonsTachesServices;
        private readonly IHokenDbContext _context;

        public Handler(ITachesService tachesService, ILiaisonsTachesService liaisonsTachesService, IHokenDbContext context)
        {
            _tachesServices = tachesService;
            _liaisonsTachesServices = liaisonsTachesService;
            _context = context;
        }

        public async Task<Tache> Handle(ModifierTacheCommand request, CancellationToken cancellationToken)
        {
            _ = await _liaisonsTachesServices.GetLiaisonTacheIdAsync(request.Tache.Id, cancellationToken);

            if (request.Tache.Id == Guid.Empty || request.Tache.ExterneId == Guid.Empty)
            {
                throw new ArgumentException("La tâche doit avoir un Id et un Id externe.");
            }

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
