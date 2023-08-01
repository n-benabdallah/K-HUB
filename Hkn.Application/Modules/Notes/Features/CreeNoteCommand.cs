using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Temporaries.Users.Interfaces;
using MediatR;
using System.Security.Claims;

namespace Hkn.Application.Modules.Notes.Features;

public class CreeNoteCommand : IRequest<Note>
{
    public required ClaimsPrincipal Principal { get; set; }

    public required Note Note { get; set; }

    private class Handler : IRequestHandler<CreeNoteCommand, Note>
    {
        private readonly IUsersService _usersService;
        private readonly INotesService _notesServices;

        public Handler(INotesService notesServices, IUsersService usersService)
        {
            _notesServices = notesServices;
            _usersService = usersService;
        }

        public async Task<Note> Handle(CreeNoteCommand request, CancellationToken cancellationToken)
        {
            Claim? claim = request.Principal.FindFirst(ClaimTypes.NameIdentifier);
            request.Note.CreatedById = Guid.Parse(claim!.Value);

            Note note = await _notesServices
                .CreateNoteAsync(request.Principal, request.Note, cancellationToken);

            return note;
        }
    }
}
