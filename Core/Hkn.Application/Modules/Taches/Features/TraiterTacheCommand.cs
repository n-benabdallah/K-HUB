using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using MediatR;

namespace Hkn.Application.Modules.Taches.Features;
public class TraiterTacheCommand : IRequest<Tache>
{
    public required Guid Id { get; set; }
    private class Handler : IRequestHandler<TraiterTacheCommand, Tache>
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

        public async Task<Tache> Handle(TraiterTacheCommand request, CancellationToken cancellationToken)
        {
            LienTache lien = await _liensTachesServices.GetLienTacheByIdAsync(request.Id, cancellationToken);
            Tache dto = await _tachesServices.GetTacheByIdAsync(lien.ModuleId, cancellationToken);

            if (dto.Statut is TacheStatut.Termine)
            {
                throw new ArgumentException(
                    "Cette tâche est terminée.");
            }

            dto.Statut = TacheStatut.EnCours;
            
            if (dto.DebutTraitementDate == null)
            {
                dto.DebutTraitementDate = DateTime.Now;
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
