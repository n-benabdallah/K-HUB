using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.LiaisonsNotes.Notes.Enums;
using Hkn.Application.Modules.LiaisonsNotes.Notes.Interfaces;
using Hkn.Application.Modules.LiaisonsNotes.Notes.Models;
using Hkn.Domain.Modules.LiaisonsNotes.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.Modules.LiaisonsNotes.Notes.Features;
public class PublierNoteCommand : IRequest<Note>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<PublierNoteCommand, Note>
    {
        private readonly INotesService _notesServices;
        private readonly IHokenDbContext _context;

        public Handler(INotesService notesService, IHokenDbContext context)
        {
            _notesServices = notesService;
            _context = context;
        }

        public async Task<Note> Handle(PublierNoteCommand request, CancellationToken cancellationToken)
        {
            LiaisonNoteEntity? liaisonNote = await _context.LiaisonsNotes.FirstOrDefaultAsync(r => r.Id == request.Id);

            if (liaisonNote == null)
            {
                throw new ArgumentException(
                    "Cette note n'existe pas.");
            }

            Note dto = await _notesServices.GetNoteIdAsync(liaisonNote.ExterneSystemeId, cancellationToken);

            dto.Statut = NoteStatut.Publie;
            dto.PublicationDate = DateTime.Now;

            Note note = await _notesServices
                .UpdateNoteAsync(
                    dto,
                    cancellationToken);

            return note;
        }
    }
}
