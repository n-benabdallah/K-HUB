using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;
using System.Security.Claims;

namespace Hkn.Application.Modules.Notes.Features;

public class CreerNoteCommand : IRequest<Note>
{
    public required ClaimsPrincipal Principal { get; set; }

    public required Note Note { get; set; }

    private class Handler : IRequestHandler<CreerNoteCommand, Note>
    {
        private readonly INotesService _notesServices;

        public Handler(INotesService notesServices)
        {
            _notesServices = notesServices;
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

            return note;
        }
    }
}
