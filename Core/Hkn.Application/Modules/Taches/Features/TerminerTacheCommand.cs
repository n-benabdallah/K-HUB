using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using MediatR;

namespace Hkn.Application.Modules.Taches.Features;
public class TerminerTacheCommand : IRequest<Tache>
{
    public required Guid Id { get; set; }
    private class Handler : IRequestHandler<TerminerTacheCommand, Tache>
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

        public async Task<Tache> Handle(TerminerTacheCommand request, CancellationToken cancellationToken)
        {
            LienTache lien = await _liensTachesServices.GetLienTacheByIdAsync(request.Id, cancellationToken);
            Tache dto = await _tachesServices.GetTacheByIdAsync(lien.ModuleId, cancellationToken);

            if (dto.Statut is TacheStatut.Termine)
            {
                throw new ArgumentException(
                    "Cette tâche est déjà terminée.");
            }

            dto.Statut = TacheStatut.Termine;

            if (dto.DebutTraitementDate == null)
            {
                dto.DebutTraitementDate = DateTime.Now;
            }

            if (dto.FinTraitementDate == null)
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
