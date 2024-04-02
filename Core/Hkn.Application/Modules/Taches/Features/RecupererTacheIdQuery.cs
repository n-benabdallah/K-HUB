using MediatR;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;

namespace Hkn.Application.Modules.Taches.Features;
public class RecupererTacheIdQuery : IRequest<LienTache>
{
    public required Guid Id { get; set; }

    public class Handler : IRequestHandler<RecupererTacheIdQuery, LienTache>
    {
        private readonly ILiensTachesService _liensTachesServices;
        private readonly ILiensNotesService _liensNotesServices;
        private readonly ITachesService _tachesServices;
        private readonly INotesService _notesServices;

        public Handler(ILiensTachesService liensTachesService, ITachesService tachesServices, ILiensNotesService liensNotesServices, INotesService notesServices)
        {
            _liensTachesServices = liensTachesService;
            _liensNotesServices = liensNotesServices;
            _tachesServices = tachesServices;
            _notesServices = notesServices;
        }

        public async Task<LienTache> Handle(RecupererTacheIdQuery request, CancellationToken cancellationToken)
        {
            LienTache lien = await _liensTachesServices.GetLienTacheIdAsync(request.Id, cancellationToken);
            lien.Tache = await _tachesServices.GetTacheIdAsync(lien.ModuleId, cancellationToken);

            lien.Tache.LiensNotes = _liensNotesServices.GetLiensNotesCoucheMetier(lien.Tache.Id, LienNoteCoucheMetier.Tache, cancellationToken);

            // TODO : supprimer après récupération via la liste des notes dans le service
            foreach (LienNote lienNote in lien.Tache.LiensNotes)
            {
                lienNote.Note = await _notesServices.GetNoteIdAsync(lienNote.ModuleId, cancellationToken);
            }

            return lien;
        }
    }
}
