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
    public class ObtenirNoteQuery : IRequest<Note>
    {
        public required ClaimsPrincipal Principal { get; set; }

        public required Guid NoteId { get; set; }

        private class Handler : IRequestHandler<ObtenirNoteQuery, Note>
        {
            private readonly INotesServices _notesServices;

            public Handler(INotesServices notesServices)
            {
                _notesServices = notesServices;
            }

            public async Task<Note> Handle(ObtenirNoteQuery request, CancellationToken cancellationToken)
            {
                Note note = await _notesServices
                    .GetNoteAsync(request.Principal, request.NoteId, cancellationToken);

                return note;
            }
        }
    }
}
