using Hkn.Application.Common.Abstractions;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;
using System.Security.Claims;

namespace Hkn.Application.Modules.Notes.Features;

public class ObtenirNoteQuery : IRequest<Note>, IClaimsPrincipal
{
    public required ClaimsPrincipal Principal { get; set; }

    public required Guid NoteId { get; set; }

    private class Handler : IRequestHandler<ObtenirNoteQuery, Note>
    {
        private readonly INotesService _notesServices;

        public Handler(INotesService notesServices)
        {
            _notesServices = notesServices;
        }

        public async Task<Note> Handle(ObtenirNoteQuery request, CancellationToken cancellationToken)
        {
            Note note = await _notesServices
                .GetNoteAsync(
                    request.Principal,
                    request.NoteId,
                    cancellationToken);

            return note;
        }
    }
}
