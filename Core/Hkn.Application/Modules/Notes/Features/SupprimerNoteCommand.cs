using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Domain.Application.LiaisonsNotes.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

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
            LiaisonNotesEntity? liaisonNote = await _context.LiaisonNotes.FirstOrDefaultAsync(r => r.ExterneId == request.Id);

            if (liaisonNote == null)
            {
                throw new ArgumentException(
                    "Cette note n'existe pas.");
            }

            Note dto = await _notesServices.GetNoteIdAsync(liaisonNote.ExterneId, cancellationToken);

            Note note = await _notesServices
                .DeleteNoteAsync(
                    dto,
                    cancellationToken);

            return note;
        }
    }
}
