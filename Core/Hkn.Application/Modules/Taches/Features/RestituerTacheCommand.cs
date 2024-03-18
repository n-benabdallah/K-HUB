using Hkn.Application.Application.LiaisonsNotes.Enums;
using Hkn.Application.Application.LiaisonsNotes.Interfaces;
using Hkn.Application.Application.LiaisonsNotes.Models;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Domain.Application.LiaisonsNotes.Entities;
using Hkn.Domain.Application.LiaisonsTaches.Entities;
using Hkn.Domain.Modules.Notes.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.Modules.Taches.Features;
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

            return tache;
        }
    }
}
