using Hkn.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Domain.Application.LienTaches.Entities;

namespace Hkn.Application.Modules.Taches.Features;
public class RestituerTacheCommand : IRequest<Tache>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<RestituerTacheCommand, Tache>
    {
        private readonly ITachesService _tachesServices;
        private readonly ILiensNotesService _liensNotesServices;
        private readonly INotesService _notesServices;
        private readonly IHokenDbContext _context;

        public Handler(ITachesService tachesService, IHokenDbContext context, ILiensNotesService liensNotesService, INotesService notesService)
        {
            _tachesServices = tachesService;
            _liensNotesServices = liensNotesService;
            _notesServices = notesService;
            _context = context;
        }

        public async Task<Tache> Handle(RestituerTacheCommand request, CancellationToken cancellationToken)
        {
            // TODO : passer via le service
            LienTacheEntity? lienTache = await _context.LiensTaches.FirstOrDefaultAsync(r => r.Id == request.Id);

            if (lienTache == null)
            {
                throw new ArgumentException(
                    "Cette tache n'existe pas.");
            }

            // Récupération des notes associées
            List<LienNote> liensListe = await _liensNotesServices.FilterLiensNotesAsync(new LienNoteFiltre() { CoucheMetier = LienNoteCoucheMetier.Tache, CoucheMetierId = request.Id });
            // TODO : revoir la manière de gérer la cascade
            foreach (LienNote lienNote in liensListe)
            {
                Note note = await _notesServices.GetNoteIdAsync(lienNote.ModuleId);
                if (lienTache.SuppressionDate == lienNote.SuppressionDate)
                {
                    await _notesServices.RestoreNoteAsync(note, cancellationToken);
                }
            }

            Tache dto = await _tachesServices.GetTacheIdAsync(lienTache.ModuleId, cancellationToken);


            // TODO : service restauration LienTache

            Tache tache = await _tachesServices
                .RestoreTacheAsync(
                    dto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return tache;
        }
    }
}
