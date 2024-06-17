using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;

namespace Hkn.Application.Modules.Notes.Features;
public class SupprimerNoteCommand : IRequest<Note>
{
    public required Guid Id { get; set; }
    public Guid SuppressionToken { get; set; } = Guid.NewGuid();

    private class Handler : IRequestHandler<SupprimerNoteCommand, Note>
    {
        private readonly ILiensNotesService _liensNotesServices;
        private readonly INotesService _notesServices;
        private readonly IHokenDbContext _context;

        public Handler(INotesService notesService, ILiensNotesService liensNotesService, IHokenDbContext context)
        {
            _liensNotesServices = liensNotesService;
            _notesServices = notesService;
            _context = context;
        }

        public async Task<Note> Handle(SupprimerNoteCommand request, CancellationToken cancellationToken)
        {
            LienNote lienNote = await _liensNotesServices.GetLienNoteByIdAsync(request.Id, cancellationToken);

            Note dto = await _notesServices.GetNoteByIdAsync(lienNote.ModuleId, cancellationToken);

            Note note = await _notesServices
                .DeleteNoteAsync(
                    dto.ModuleId,
                    cancellationToken);

            _ = await _liensNotesServices
                    .DeleteLienNoteAsync(
                        request.Id,
                        request.SuppressionToken,
                        cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return note;
        }
    }
}
