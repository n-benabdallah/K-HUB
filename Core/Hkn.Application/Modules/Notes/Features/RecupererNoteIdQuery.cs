using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;

namespace Hkn.Application.Modules.Notes.Features;
public class RecupererNoteIdQuery : IRequest<Note>
{
    public required Guid Id { get; set; }

    public class Handler : IRequestHandler<RecupererNoteIdQuery, Note>
    {
        private readonly INotesService _notesServices;

        public Handler(INotesService notesService)
        {
            _notesServices = notesService;
        }

        public async Task<Note> Handle(RecupererNoteIdQuery request, CancellationToken cancellationToken)
        {
            Note note = await _notesServices.GetNoteIdAsync(request.Id, cancellationToken);

            return note;
        }
    }
}
