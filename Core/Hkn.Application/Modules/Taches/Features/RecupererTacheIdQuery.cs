using MediatR;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;

namespace Hkn.Application.Modules.Taches.Features;
public class RecupererTacheIdQuery : IRequest<LiaisonTache>
{
    public required Guid Id { get; set; }

    public class Handler : IRequestHandler<RecupererTacheIdQuery, LiaisonTache>
    {
        private readonly ILiaisonsTachesService _liaisonsTachesServices;
        private readonly ILiaisonsNotesService _liaisonsNotesServices;
        private readonly ITachesService _tachesServices;
        private readonly INotesService _notesServices;


        public Handler(ILiaisonsTachesService liaisonsTachesService, ITachesService tachesServices, ILiaisonsNotesService liaisonsNotesServices, INotesService notesServices)
        {
            _liaisonsTachesServices = liaisonsTachesService;
            _liaisonsNotesServices = liaisonsNotesServices;
            _tachesServices = tachesServices;
            _notesServices = notesServices;
        }

        public async Task<LiaisonTache> Handle(RecupererTacheIdQuery request, CancellationToken cancellationToken)
        {
            LiaisonTache liaison = await _liaisonsTachesServices.GetLiaisonTacheIdAsync(request.Id, cancellationToken);
            liaison.Tache = await _tachesServices.GetTacheIdAsync(liaison.ExterneSystemeId, cancellationToken);

            liaison.Tache.LiaisonsNotes = _liaisonsNotesServices.GetLiaisonsNotesCoucheMetier(liaison.Tache.Id, LiaisonNoteCoucheMetier.Tache, cancellationToken);

            foreach (LiaisonNote liaisonNote in liaison.Tache.LiaisonsNotes)
            {
                liaisonNote.Note = await _notesServices.GetNoteIdAsync(liaisonNote.ExterneSystemeId, cancellationToken);
            }

            return liaison;
        }
    }
}
