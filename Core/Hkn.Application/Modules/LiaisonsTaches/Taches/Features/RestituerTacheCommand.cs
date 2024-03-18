using Hkn.Application.Modules.LiaisonsNotes.Models;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.LiaisonsNotes.Enums;
using Hkn.Application.Modules.LiaisonsNotes.Interfaces;
using Hkn.Application.Modules.LiaisonsNotes.Notes.Interfaces;
using Hkn.Application.Modules.LiaisonsNotes.Notes.Models;
using Hkn.Application.Modules.LiaisonsTaches.Taches.Interfaces;
using Hkn.Application.Modules.LiaisonsTaches.Taches.Models;
using Hkn.Domain.Modules.LiaisonsTaches.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.Modules.LiaisonsTaches.Taches.Features;
public class RestituerTacheCommand : IRequest<Tache>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<RestituerTacheCommand, Tache>
    {
        private readonly ITachesService _tachesServices;
        private readonly ILiaisonsNotesService _liaisonsNotesServices;
        private readonly INotesService _notesServices;
        private readonly IHokenDbContext _context;

        public Handler(ITachesService tachesService, IHokenDbContext context, ILiaisonsNotesService liaisonsNotesService, INotesService notesService)
        {
            _tachesServices = tachesService;
            _liaisonsNotesServices = liaisonsNotesService;
            _notesServices = notesService;
            _context = context;
        }

        public async Task<Tache> Handle(RestituerTacheCommand request, CancellationToken cancellationToken)
        {
            LiaisonTacheEntity? liaisonTache = await _context.LiaisonsTaches.FirstOrDefaultAsync(r => r.Id == request.Id);

            if (liaisonTache == null)
            {
                throw new ArgumentException(
                    "Cette tache n'existe pas.");
            }

            // Récupération des notes associées
            List<LiaisonNote> liaisonsListe = await _liaisonsNotesServices.FilterLiaisonsNotesAsync(new LiaisonNoteFiltre() { CoucheMetier = LiaisonNoteCoucheMetier.Tache, CoucheMetierId = request.Id });
            foreach (LiaisonNote liaisonNote in liaisonsListe)
            {
                Note note = await _notesServices.GetNoteIdAsync(liaisonNote.ExterneSystemeId);
                if (liaisonTache.SuppressionDate == liaisonNote.SuppressionDate)
                {
                    await _notesServices.RestoreNoteAsync(note, cancellationToken);
                }
            }

            Tache dto = await _tachesServices.GetTacheIdAsync(liaisonTache.ExterneSystemeId, cancellationToken);

            Tache tache = await _tachesServices
                .RestoreTacheAsync(
                    dto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return tache;
        }
    }
}
