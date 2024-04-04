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
        private readonly ILiensTachesService _liensTachesServices;
        private readonly ITachesService _tachesServices;
        private readonly ILiensNotesService _liensNotesServices;
        private readonly INotesService _notesServices;
        private readonly IHokenDbContext _context;

        public Handler(ITachesService tachesService, IHokenDbContext context, ILiensNotesService liensNotesService, INotesService notesService, ILiensTachesService liensTachesServices)
        {
            _tachesServices = tachesService;
            _liensNotesServices = liensNotesService;
            _notesServices = notesService;
            _context = context;
            _liensTachesServices = liensTachesServices;
        }

        public async Task<Tache> Handle(RestituerTacheCommand request, CancellationToken cancellationToken)
        {
            LienTache lienTache = await _liensTachesServices.GetLienTacheIdAsync(request.Id, cancellationToken);

            // Récupération des notes associées
            List<LienNote> liensListe = await _liensNotesServices.FilterLiensNotesAsync(new LienNoteFiltre() { CoucheMetier = LienNoteCoucheMetier.Tache, CoucheMetierId = request.Id });

            liensListe = liensListe
                .Where(n => n.SuppressionDate == lienTache.SuppressionDate)
                .ToList();

            foreach (LienNote lienNote in liensListe)
            {
                if (lienNote.Note == null)
                {
                    throw new ArgumentNullException(nameof(lienNote.Note));
                }

                await _notesServices.RestoreNoteAsync(lienNote.Note, cancellationToken);
            }

            Tache dto = await _tachesServices.GetTacheIdAsync(lienTache.ModuleId, cancellationToken);

            Tache tache = await _tachesServices
                .RestoreTacheAsync(
                    dto,
                    cancellationToken);

            _ = await _liensTachesServices
                .RestoreLienTacheAsync(
                    lienTache,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return tache;
        }
    }
}
