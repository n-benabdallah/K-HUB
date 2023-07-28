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
    public class ObtenirNotesQuery : IRequest<IEnumerable<Note>>
    {
        public required ClaimsPrincipal Principal { get; set; }

        private class Handler : IRequestHandler<ObtenirNotesQuery, IEnumerable<Note>>
        {
            private readonly INotesServices _notesServices;

            public Handler(INotesServices notesServices)
            {
                _notesServices = notesServices;
            }

            public async Task<IEnumerable<Note>> Handle(ObtenirNotesQuery request, CancellationToken cancellationToken)
            {
                IEnumerable<Note> note = await _notesServices
                    .GetNotesAsync(request.Principal, false, cancellationToken);

                return note;
            }
        }
    }
}
