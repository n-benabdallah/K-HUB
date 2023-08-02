using Hkn.Application.Common;
using Hkn.Application.Common.Abstractions;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;
using System.Security.Claims;

namespace Hkn.Application.Modules.Notes.Features;

public class CreerNoteCommand : IRequest<Note>, IClaimsPrincipal
{
    public required ClaimsPrincipal Principal { get; set; }

    public required Note Note { get; set; }

    private class Handler : IRequestHandler<CreerNoteCommand, Note>
    {
        private readonly INotesService _notesServices;
        private readonly IHokenDbContext _context;

        public Handler(INotesService notesServices, IHokenDbContext context)
        {
            _notesServices = notesServices;
            _context = context;
        }

        public async Task<Note> Handle(CreerNoteCommand request, CancellationToken cancellationToken)
        {
            Claim? claim = request.Principal.FindFirst(ClaimTypes.NameIdentifier);
            request.Note.CreatedById = Guid.Parse(claim!.Value);

            Note note = await _notesServices
                .CreateNoteAsync(
                    request.Principal,
                    request.Note,
                    cancellationToken);

            _ = await _context.SaveChangesAsync(cancellationToken);

            return note;
        }
    }
}
