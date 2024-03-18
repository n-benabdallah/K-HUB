using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.LiaisonsNotes.Notes.Enums;
using Hkn.Application.Modules.LiaisonsNotes.Notes.Interfaces;
using Hkn.Application.Modules.LiaisonsNotes.Notes.Models;
using Hkn.Domain.Modules.LiaisonsNotes.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.Modules.LiaisonsNotes.Notes.Features;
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
            LiaisonNoteEntity? liaisonNote = await _context.LiaisonsNotes.FirstOrDefaultAsync(r => r.Id == request.Note.Id);

            if (liaisonNote == null)
            {
                throw new ArgumentException(
                    "Cette note n'existe pas.");
            }

            Note dto = request.Note;

            if (dto.Statut == NoteStatut.Publie && dto.PublicationDate == null)
            {
                dto.PublicationDate = DateTime.UtcNow;
            }

            Note note = await _notesServices
                .UpdateNoteAsync(
                    dto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return note;
        }
    }
}
