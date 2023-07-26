using Hkn.Module.Notes.Models;
using Hkn.Module.Notes.Services;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Application.Mediators
{
    public class CreeNoteCommand : IRequest<Note>
    {
        public required ClaimsPrincipal Principal { get; set; }

        public required Note Note { get; set; }

        private class Handler : IRequestHandler<CreeNoteCommand, Note>
        {
            private readonly INotesServices _notesServices;

            public Handler(INotesServices notesServices)
            {
                _notesServices = notesServices;
            }

            public async Task<Note> Handle(CreeNoteCommand request, CancellationToken cancellationToken)
            {
                Note note = await _notesServices
                    .CreateNoteAsync(request.Principal, request.Note, cancellationToken);

                return note;
            }
        }
    }
}
