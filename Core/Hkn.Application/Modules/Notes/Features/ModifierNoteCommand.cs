using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;

namespace Hkn.Application.Modules.Notes.Features;
public class ModifierNoteCommand : IRequest<Note>
{
    public required Note Note { get; set; }

    private class Handler : IRequestHandler<ModifierNoteCommand, Note>
    {
        private readonly ILiaisonsNotesService _liaisonsNotesServices;
        private readonly INotesService _notesServices;
        private readonly IHokenDbContext _context;

        public Handler(INotesService notesService, ILiaisonsNotesService liaisonsNotesService, IHokenDbContext context)
        {
            _liaisonsNotesServices = liaisonsNotesService;
            _notesServices = notesService;
            _context = context;
        }

        public async Task<Note> Handle(ModifierNoteCommand request, CancellationToken cancellationToken)
        {
            if (request.Note.Id == Guid.Empty || request.Note.ExterneId == Guid.Empty)
            {
                throw new ArgumentException("La note doit avoir un Id et un Id externe.");
            }

            _ = await _liaisonsNotesServices.GetLiaisonNoteIdAsync(request.Note.Id, cancellationToken);

            Note dto = request.Note;

            Note note = await _notesServices
                .UpdateNoteAsync(
                    dto,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return note;
        }
    }
}
