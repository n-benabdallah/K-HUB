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
        private readonly ILiensTachesService _liensTachesServices;
        private readonly ILiensNotesService _liensNotesServices;
        private readonly INotesService _notesServices;
        private readonly IHokenDbContext _context;

        public Handler(ITachesService tachesService, ILiensTachesService liensTachesService, IHokenDbContext context, ILiensNotesService liensNotesService, INotesService notesService)
        {
            _tachesServices = tachesService;
            _liensTachesServices = liensTachesService;
            _liensNotesServices = liensNotesService;
            _notesServices = notesService;
            _context = context;
        }

        public async Task<Tache> Handle(SupprimerTacheCommand request, CancellationToken cancellationToken)
        {
            LienTache lienTache = await _liensTachesServices.GetLienTacheIdAsync(request.Id, cancellationToken);

            Tache dto = await _tachesServices.GetTacheIdAsync(lienTache.ModuleId, cancellationToken);

            // TODO : service suppression LienTache

            Tache tache = await _tachesServices
                .DeleteTacheAsync(
                    dto,
                    cancellationToken);

            // Suppression des notes associées
            List<LienNote> liensListe = await _liensNotesServices.FilterLiensNotesAsync(new LienNoteFiltre() { CoucheMetier = LienNoteCoucheMetier.Tache, CoucheMetierId = request.Id });
            // TODO : revoir la manière de gérer la cascade
            foreach (LienNote lienNote in liensListe)
            {
                if (!lienNote.EstSupprime)
                {
                    Note note = await _notesServices.GetNoteIdAsync(lienNote.ModuleId);
                    await _notesServices.DeleteNoteAsync(note, cancellationToken);
                }
            }

            _ = await _context.SaveChangesAsync(cancellationToken);

            return tache;
        }
    }
}
