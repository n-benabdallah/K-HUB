using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;

namespace Hkn.Application.Modules.Notes.Features;
public class RestaurerNoteCommand : IRequest<Note>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<RestaurerNoteCommand, Note>
    {
        private readonly ILiensNotesService _liensNotesServices;
        private readonly INotesService _notesServices;
        private readonly IHokenDbContext _context;

        public Handler(ILiensNotesService liensNotesService, INotesService notesService, IHokenDbContext context)
        {
            _liensNotesServices = liensNotesService;
            _notesServices = notesService;
            _context = context;
        }

        public async Task<Note> Handle(RestaurerNoteCommand request, CancellationToken cancellationToken)
        {
            LienNote lienNote = await _liensNotesServices.GetLienNoteByIdAsync(request.Id, cancellationToken);

            Note dto = await _notesServices.GetNoteByIdAsync(lienNote.ModuleId, cancellationToken);

            Note note = await _notesServices
                .RestoreNoteAsync(
                    dto.ModuleId,
                    cancellationToken);

            _ = await _liensNotesServices
                .RestoreLienNoteAsync(
                    request.Id,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return note;
        }
    }
}
