using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;

namespace Hkn.Application.Modules.Notes.Features;
public class ModifierNoteCommand : IRequest<Note>
{
    public required Note Note { get; set; }

    private class Handler : IRequestHandler<ModifierNoteCommand, Note>
    {
        private readonly INotesService _notesServices;
        private readonly IHokenDbContext _context;

        public Handler(INotesService notesService, IHokenDbContext context)
        {
            _notesServices = notesService;
            _context = context;
        }

        public async Task<Note> Handle(ModifierNoteCommand request, CancellationToken cancellationToken)
        {
            var liaisonNote = await _context.LiaisonNotes.FindAsync(request.Note.Id, cancellationToken);

            Note dto = request.Note;

            if (dto.Statut == NoteStatut.Publie && dto.PublicationDate == null)
            {
                dto.PublicationDate = DateTime.UtcNow;
            }

            Note note = await _notesServices
                .UpdateNoteAsync(
                    dto,
                    cancellationToken);

            return note;
        }
    }
}
