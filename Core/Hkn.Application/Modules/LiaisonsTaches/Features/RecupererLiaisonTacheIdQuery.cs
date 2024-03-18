using MediatR;
using Hkn.Application.Modules.LiaisonsTaches.Interfaces;
using Hkn.Application.Modules.LiaisonsTaches.Models;
using Hkn.Application.Modules.LiaisonsTaches.Taches.Interfaces;
using Hkn.Application.Modules.LiaisonsNotes.Enums;
using Hkn.Application.Modules.LiaisonsNotes.Interfaces;
using Hkn.Application.Modules.LiaisonsNotes.Models;
using Hkn.Application.Modules.LiaisonsNotes.Notes.Interfaces;

namespace Hkn.Application.Modules.LiaisonsTaches.Features;
public class RecupererLiaisonTacheIdQuery : IRequest<LiaisonTache>
{
    public required Guid Id { get; set; }

    public class Handler : IRequestHandler<RecupererLiaisonTacheIdQuery, LiaisonTache>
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

        public async Task<LiaisonTache> Handle(RecupererLiaisonTacheIdQuery request, CancellationToken cancellationToken)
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
