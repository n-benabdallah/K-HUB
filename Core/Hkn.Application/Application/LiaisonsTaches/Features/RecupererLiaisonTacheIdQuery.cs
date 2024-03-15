using Hkn.Application.Application.LiaisonsNotes.Enums;
using Hkn.Application.Application.LiaisonsNotes.Models;
using System.Diagnostics;
using Hkn.Application.Application.LiaisonsTaches.Features;
using Hkn.Application.Application.LiaisonsTaches.Interfaces;
using Hkn.Application.Application.LiaisonsTaches.Models;
using Hkn.Application.Application.LiaisonsTaches.Services;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using MediatR;
using Hkn.Application.Application.LiaisonsNotes.Interfaces;

namespace Hkn.Application.Application.LiaisonsTaches.Features;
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
