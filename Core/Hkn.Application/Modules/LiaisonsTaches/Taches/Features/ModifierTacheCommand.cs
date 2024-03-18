using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.LiaisonsTaches.Taches.Enums;
using Hkn.Application.Modules.LiaisonsTaches.Taches.Interfaces;
using Hkn.Application.Modules.LiaisonsTaches.Taches.Models;
using Hkn.Domain.Modules.LiaisonsTaches.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.Modules.LiaisonsTaches.Taches.Features;
public class ModifierTacheCommand : IRequest<Tache>
{
    public required Tache Tache { get; set; }

    private class Handler : IRequestHandler<ModifierTacheCommand, Tache>
    {
        private readonly ITachesService _tachesServices;
        private readonly IHokenDbContext _context;


        public Handler(ITachesService tachesService, IHokenDbContext context)
        {
            _tachesServices = tachesService;
            _context = context;
        }

        public async Task<Tache> Handle(ModifierTacheCommand request, CancellationToken cancellationToken)
        {
            LiaisonTacheEntity? liaisonTache = await _context.LiaisonsTaches.FirstOrDefaultAsync(r => r.Id == request.Tache.Id);

            if (liaisonTache == null)
            {
                throw new ArgumentException(
                    "Cette tache n'existe pas.");
            }

            Tache dto = request.Tache;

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
