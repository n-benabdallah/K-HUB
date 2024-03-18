using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.LiaisonsNotes.Notes.Interfaces;
using Hkn.Application.Modules.LiaisonsNotes.Notes.Models;
using Hkn.Domain.Modules.LiaisonsNotes.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.Modules.LiaisonsNotes.Notes.Features;
public class RecupererNoteIdQuery : IRequest<Note>
{
    public required Guid Id { get; set; }

    public class Handler : IRequestHandler<RecupererNoteIdQuery, Note>
    {
        private readonly INotesService _notesServices;
        private readonly IHokenDbContext _context;


        public Handler(INotesService notesService, IHokenDbContext context)
        {
            _notesServices = notesService;
            _context = context;
        }

        public async Task<Note> Handle(RecupererNoteIdQuery request, CancellationToken cancellationToken)
        {
            LiaisonNoteEntity? liaisonNote = await _context.LiaisonsNotes.FirstOrDefaultAsync(r => r.ExterneSystemeId == request.Id);
            //LiaisonNotesEntity? liaisonNote = await _context.LiaisonNotes.FindAsync(request.Id, cancellationToken);

            if (liaisonNote == null)
            {
                throw new ArgumentException(
                    "Cette note n'existe pas.");
            }

            Note note = await _notesServices.GetNoteIdAsync(liaisonNote.ExterneSystemeId, cancellationToken);

            return note;
        }
    }
}
