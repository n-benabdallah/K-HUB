using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;

namespace Hkn.Application.Modules.Notes.Features;
public class RecupererNoteExterneIdQuery : IRequest<Note>
{
    public required Guid ExterneId { get; set; }

    public class Handler : IRequestHandler<RecupererNoteExterneIdQuery, Note>
    {
        private readonly INotesService _notesServices;

        public Handler(INotesService notesService)
        {
            _notesServices = notesService;
        }

        public async Task<Note> Handle(RecupererNoteExterneIdQuery request, CancellationToken cancellationToken)
        {
            Note note = await _notesServices.GetNoteExterneIdAsync(request.ExterneId, cancellationToken);

            return note;
        }
    }
}
