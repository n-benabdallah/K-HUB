using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using Hkn.Application.Temporaries.Projets.Interfaces;
using MediatR;
using System.Security.Claims;

namespace Hkn.Application.Temporaries.Projets.Features;

public class ObtenirProjetNotesQuery : IRequest<IEnumerable<Note>>
{
    public required ClaimsPrincipal Principal { get; set; }

    public required Guid ProjetId { get; set; }

    private class Handler : IRequestHandler<ObtenirProjetNotesQuery, IEnumerable<Note>>
    {
        private readonly IProjetsService _projetsServices;
        private readonly INotesService _notesServices;

        public Handler(
            IProjetsService projetsServices,
            INotesService notesServices)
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
