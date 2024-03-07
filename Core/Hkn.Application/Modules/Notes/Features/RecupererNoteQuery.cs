using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;

namespace Hkn.Application.Modules.Notes.Features;
public class RecupererNoteQuery : IRequest<Note>
{
    public required Guid Id { get; set; }

    public class Handler : IRequestHandler<RecupererNoteQuery, Note>
    {
        private readonly INotesService _notesServices;

        public Handler(INotesService notesService)
        {
            _notesServices = notesService;
        }

        public async Task<Note> Handle(RecupererNoteQuery request, CancellationToken cancellationToken)
        {
            Note note = await _notesServices.GetNoteAsync(request.Id, cancellationToken);

            return note;
        }
    }
}
