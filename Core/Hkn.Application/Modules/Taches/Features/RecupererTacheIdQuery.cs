using Hkn.Application.Application.LiaisonsNotes.Enums;
using Hkn.Application.Application.LiaisonsNotes.Interfaces;
using Hkn.Application.Application.LiaisonsNotes.Models;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Domain.Application.LiaisonsTaches.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.Modules.Taches.Features;
public class RecupererTacheIdQuery : IRequest<Tache>
{
    public required Guid Id { get; set; }

    public class Handler : IRequestHandler<RecupererTacheIdQuery, Tache>
    {
        private readonly ILiaisonsNotesService _liaisonsNotesServices;
        private readonly INotesService _notesServices;
        private readonly ITachesService _tachesServices;
        private readonly IHokenDbContext _context;

        public Handler(ITachesService tachesService, IHokenDbContext context, ILiaisonsNotesService liaisonsNotesServices, INotesService notesServices)
        {
            _liaisonsNotesServices = liaisonsNotesServices;
            _notesServices = notesServices;
            _tachesServices = tachesService;
            _context = context;
        }

        public async Task<Tache> Handle(RecupererTacheIdQuery request, CancellationToken cancellationToken)
        {
            LiaisonTacheEntity? liaisonTache = await _context.LiaisonsTaches.FirstOrDefaultAsync(r => r.Id == request.Id);

            if (liaisonTache == null)
            {
                throw new ArgumentException(
                    "Cette tache n'existe pas.");
            }

            Tache tache = await _tachesServices.GetTacheIdAsync(liaisonTache.ExterneSystemeId, cancellationToken);

            tache.LiaisonsNotes = _liaisonsNotesServices.GetLiaisonsNotesCoucheMetier(tache.Id, LiaisonNoteCoucheMetier.Tache, cancellationToken);

            foreach(LiaisonNote liaisonNote in tache.LiaisonsNotes)
            {
                liaisonNote.Note = await _notesServices.GetNoteIdAsync(liaisonNote.ExterneSystemeId, cancellationToken);
            }
            
            return tache;
        }
    }
}
