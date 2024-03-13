using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Domain.Application.LiaisonsNotes.Entities;
using MediatR;

namespace Hkn.Application.Modules.Notes.Features;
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
            LiaisonNotesEntity? liaisonNote = await _context.LiaisonNotes.FindAsync(request.Id, cancellationToken);

            if (liaisonNote != null)
            {
                
            
                //Note note = await _notesServices.GetNoteIdAsync(liaisonNote.NoteId, cancellationToken);
                Note note = await _notesServices.GetNoteExterneIdAsync(liaisonNote.Id, cancellationToken);
                return note;

            }

            // TODO à corriger
            return new Note();
        }
    }
}
