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
    public class ObtenirProjetNotesQuery : IRequest<IEnumerable<Note>>
    {
        public required ClaimsPrincipal Principal { get; set; }

        public required Guid ProjetId { get; set; }

        private class Handler : IRequestHandler<ObtenirProjetNotesQuery, IEnumerable<Note>>
        {
            private readonly IProjetsServices _projetsServices;
            private readonly INotesServices _notesServices;

            public Handler(
                IProjetsServices projetsServices,
                INotesServices notesServices)
            {
                _projetsServices = projetsServices;
                _notesServices = notesServices;
            }

            public async Task<IEnumerable<Note>> Handle(ObtenirProjetNotesQuery request, CancellationToken cancellationToken)
            {
                IEnumerable<Note> notes = await _notesServices
                    .GetNotesByRelatedAsync(request.Principal, request.ProjetId, true, cancellationToken);

                return notes;
            }
        }
    }
}
