using Hkn.Application.Application.LiaisonsNotes.Interfaces;
using Hkn.Application.Application.LiaisonsNotes.Models;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Taches.Interfaces;
using MediatR;

namespace Hkn.Application.Application.LiaisonsNotes.Features;
public class RecupererLiaisonNoteIdQuery : IRequest<LiaisonNote>
{
    public required Guid Id { get; set; }

    public class Handler : IRequestHandler<RecupererLiaisonNoteIdQuery, LiaisonNote>
    {
        private readonly ILiaisonsNotesService _liaisonsNotesServices;
        private readonly INotesService _notesServices;

        public Handler(ILiaisonsNotesService liaisonsNotesService, INotesService notesServices)
        {
            _liaisonsNotesServices = liaisonsNotesService;
            _notesServices = notesServices;
        }

        public async Task<LiaisonNote> Handle(RecupererLiaisonNoteIdQuery request, CancellationToken cancellationToken)
        {
            LiaisonNote liaison = await _liaisonsNotesServices.GetLiaisonNoteIdAsync(request.Id, cancellationToken);

            liaison.Note = await _notesServices.GetNoteIdAsync(liaison.ExterneSystemeId, cancellationToken);

            return liaison;
        }
    }
}
