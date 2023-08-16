using Hkn.Application.Common;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Hkn.Application.Modules.Notes.Features;

public class SupprimerNoteCommand : IRequest<Note>
{
    public required Guid NoteId { get; set; }

    private class Handler : IRequestHandler<SupprimerNoteCommand, Note>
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

        public async Task<Note> Handle(SupprimerNoteCommand request, CancellationToken cancellationToken)
        {
            Note note = await _notesServices
                .DeleteNoteAsync(
                    request.NoteId,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return note;
        }
    }
}
