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
            LiaisonTache liaison = await _liaisonsTachesServices.GetLiaisonTacheIdAsync(request.Tache.Id, cancellationToken);

            Tache dto = await _tachesServices.GetTacheIdAsync(liaison.ExterneSystemeId, cancellationToken);

            if (dto.PublicationDate == null &&
                (dto.Statut == TacheStatut.EnCours ||
                 dto.Statut == TacheStatut.EnAttente ||
                 dto.Statut == TacheStatut.Termine ||
                 dto.Statut == TacheStatut.Publie))
            {
                dto.PublicationDate = DateTime.Now;
            }
            if (dto.DebutTraitementDate == null &&
                (dto.Statut == TacheStatut.EnCours ||
                 dto.Statut == TacheStatut.EnAttente ||
                 dto.Statut == TacheStatut.Termine))
            {
                dto.DebutTraitementDate = DateTime.Now;
            }
            if (dto.FinTraitementDate == null && dto.Statut == TacheStatut.Termine)
            {
                dto.FinTraitementDate = DateTime.Now;
            }

            Tache tache = await _tachesServices
                .UpdateTacheAsync(
                    dto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return tache;
        }
    }
}
