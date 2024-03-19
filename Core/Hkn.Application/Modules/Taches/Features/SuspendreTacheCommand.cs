using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using MediatR;

namespace Hkn.Application.Modules.Taches.Features;
public class SuspendreTacheCommand : IRequest<Tache>
{
    public required Guid Id { get; set; }
    private class Handler : IRequestHandler<SuspendreTacheCommand, Tache>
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

        public async Task<Tache> Handle(SuspendreTacheCommand request, CancellationToken cancellationToken)
        {
            LiaisonTache liaison = await _liaisonsTachesServices.GetLiaisonTacheIdAsync(request.Id, cancellationToken);

            Tache dto = await _tachesServices.GetTacheIdAsync(liaison.ExterneSystemeId, cancellationToken);
            dto.Statut = Enums.TacheStatut.EnAttente;

            Tache tache = await _tachesServices
                .UpdateTacheAsync(
                    dto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return tache;
        }
    }
}
