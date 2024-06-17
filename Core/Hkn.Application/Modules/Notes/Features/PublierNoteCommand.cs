using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;

namespace Hkn.Application.Modules.Notes.Features;
public class PublierNoteCommand : IRequest<Note>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<PublierNoteCommand, Note>
    {
        private readonly INotesService _notesServices;
        private readonly ILiensNotesService _liensNotesServices;
        private readonly IHokenDbContext _context;

        public Handler(INotesService notesService, IHokenDbContext context, ILiensNotesService liensNotesServices)
        {
            _notesServices = notesService;
            _liensNotesServices = liensNotesServices;
            _context = context;
        }

        public async Task<Note> Handle(PublierNoteCommand request, CancellationToken cancellationToken)
        {
            LienNote lien = await _liensNotesServices.GetLienNoteByIdAsync(request.Id, cancellationToken);

            Note dto = await _notesServices.GetNoteByIdAsync(lien.ModuleId, cancellationToken);

            dto.Statut = NoteStatut.Publie;

            if (dto.PublicationDate == null)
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
