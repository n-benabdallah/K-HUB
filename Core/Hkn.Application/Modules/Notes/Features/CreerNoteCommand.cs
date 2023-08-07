using Hkn.Application.Common;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Hkn.Application.Modules.Notes.Features;

public class CreerNoteCommand : IRequest<Note>
{
    public required Note Note { get; set; }

    private class Handler : IRequestHandler<CreerNoteCommand, Note>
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

        public async Task<Note> Handle(CreerNoteCommand request, CancellationToken cancellationToken)
        {
            Claim? claim = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier);
            request.Note.CreatedById = Guid.Parse(claim!.Value);

            Note note = await _notesServices
                .CreateNoteAsync(
                    request.Note,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return note;
        }
    }
}
