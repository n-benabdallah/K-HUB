using Hkn.Core.Exceptions;
using Hkn.Module.Notes.Models;
using Hkn.Module.Notes.Services;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Application.Mediators.Notes
{
    public class CreeNoteCommand : IRequest<Note>
    {
        public required ClaimsPrincipal Principal { get; set; }

        public required Note Note { get; set; }

        private class Handler : IRequestHandler<CreeNoteCommand, Note>
        {
            private readonly IUsersService _usersService;
            private readonly INotesServices _notesServices;

            public Handler(INotesServices notesServices, IUsersService usersService)
            {
                _notesServices = notesServices;
                _usersService = usersService;
            }

            public async Task<Note> Handle(CreeNoteCommand request, CancellationToken cancellationToken)
            {
                Claim? claim = request.Principal.FindFirst(ClaimTypes.Email);

                if (claim is not null)
                {
                    User user = await _usersService.GetUserAsync(request.Principal, claim.Value, cancellationToken);
                    request.Note.CreatedById = user.Id;

                    Note note = await _notesServices
                        .CreateNoteAsync(request.Principal, request.Note, cancellationToken);

                    return note;
                }

                throw new UnauthorizedAccessResourceException();
            }
        }
    }
}
