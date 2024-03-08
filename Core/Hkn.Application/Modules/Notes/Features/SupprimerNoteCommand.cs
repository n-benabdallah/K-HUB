using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;

namespace Hkn.Application.Modules.Notes.Features;
public class SupprimerNoteCommand : IRequest<Note>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<SupprimerNoteCommand, Note>
    {
        private readonly INotesService _notesServices;
        private readonly IHokenDbContext _context;

        public Handler(INotesService notesService, IHokenDbContext context)
        {
            _notesServices = notesService;
            _context = context;
        }

        public async Task<Note> Handle(SupprimerNoteCommand request, CancellationToken cancellationToken)
        {
            Note dto = await _notesServices.GetNoteIdAsync(request.Id, cancellationToken);

            Note note = await _notesServices
                .DeleteNoteAsync(
                    dto,
                    cancellationToken);

            return note;
        }
    }
}
