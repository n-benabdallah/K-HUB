using Hkn.Application.Modules.LiaisonsNotes.Interfaces;
using Hkn.Application.Modules.LiaisonsNotes.Models;
using Hkn.Application.Modules.LiaisonsNotes.Notes.Interfaces;
using MediatR;

namespace Hkn.Application.Modules.LiaisonsNotes.Features;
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
