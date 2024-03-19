using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;

namespace Hkn.Application.Modules.Notes.Features;
public class RecupererNoteIdQuery : IRequest<LiaisonNote>
{
    public required Guid Id { get; set; }

    public class Handler : IRequestHandler<RecupererNoteIdQuery, LiaisonNote>
    {
        private readonly ILiaisonsNotesService _liaisonsNotesServices;
        private readonly INotesService _notesServices;

        public Handler(ILiaisonsNotesService liaisonsNotesService, INotesService notesServices)
        {
            _liaisonsNotesServices = liaisonsNotesService;
            _notesServices = notesServices;
        }

        public async Task<LiaisonNote> Handle(RecupererNoteIdQuery request, CancellationToken cancellationToken)
        {
            LiaisonNote liaison = await _liaisonsNotesServices.GetLiaisonNoteIdAsync(request.Id, cancellationToken);

            liaison.Note = await _notesServices.GetNoteIdAsync(liaison.ExterneSystemeId, cancellationToken);

            return liaison;
        }
    }
}
