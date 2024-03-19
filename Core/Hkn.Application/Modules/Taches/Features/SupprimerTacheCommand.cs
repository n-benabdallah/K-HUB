using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Application.Modules.Taches.Services;
using Hkn.Domain.Modules.Taches.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.Modules.Taches.Features;
public class SupprimerTacheCommand : IRequest<Tache>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<SupprimerTacheCommand, Tache>
    {
        private readonly ITachesService _tachesServices;
        private readonly ILiaisonsTachesService _liaisonsTachesServices;
        private readonly ILiaisonsNotesService _liaisonsNotesServices;
        private readonly INotesService _notesServices;
        private readonly IHokenDbContext _context;

        public Handler(ITachesService tachesService, ILiaisonsTachesService liaisonsTachesService, IHokenDbContext context, ILiaisonsNotesService liaisonsNotesService, INotesService notesService)
        {
            _tachesServices = tachesService;
            _liaisonsTachesServices = liaisonsTachesService;
            _liaisonsNotesServices = liaisonsNotesService;
            _notesServices = notesService;
            _context = context;
        }

        public async Task<Tache> Handle(SupprimerTacheCommand request, CancellationToken cancellationToken)
        {
            LiaisonTache liaisonTache = await _liaisonsTachesServices.GetLiaisonTacheIdAsync(request.Id, cancellationToken);

            Tache dto = await _tachesServices.GetTacheIdAsync(liaisonTache.ExterneSystemeId, cancellationToken);

            Tache tache = await _tachesServices
                .DeleteTacheAsync(
                    dto,
                    cancellationToken);

            // Suppression des notes associées
            List<LiaisonNote> liaisonsListe = await _liaisonsNotesServices.FilterLiaisonsNotesAsync(new LiaisonNoteFiltre() { CoucheMetier = LiaisonNoteCoucheMetier.Tache, CoucheMetierId = request.Id });
            foreach (LiaisonNote liaisonNote in liaisonsListe)
            {
                if (!liaisonNote.EstSupprime)
                {
                    Note note = await _notesServices.GetNoteIdAsync(liaisonNote.ExterneSystemeId);
                    await _notesServices.DeleteNoteAsync(note, cancellationToken);
                }
            }

            _ = await _context.SaveChangesAsync(cancellationToken);

            return tache;
        }
    }
}
