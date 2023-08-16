using Hkn.Application.Common;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Hkn.Application.Modules.Notes.Features;

public class ModifierNoteCommand : IRequest<Note>
{
    public required Note Note { get; set; }

    private class Handler : IRequestHandler<ModifierNoteCommand, Note>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly INotesService _notesServices;
        private readonly IHokenDbContext _context;

        public Handler(
            IHttpContextAccessor httpContextAccessor,
            INotesService notesServices,
            IHokenDbContext context)
        {
            _httpContextAccessor = httpContextAccessor;
            _notesServices = notesServices;
            _context = context;
        }

        public async Task<Note> Handle(ModifierNoteCommand request, CancellationToken cancellationToken)
        {
            Note note = await _notesServices
                .UpdateNoteAsync(
                    request.Note,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return note;
        }
    }
}
