using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Hkn.Application.Temporaries.Projets.Features;

public class ListerProjetNotesQuery : IRequest<IEnumerable<Note>>
{
    public required Guid ProjetId { get; set; }

    private class Handler : IRequestHandler<ListerProjetNotesQuery, IEnumerable<Note>>
    {
        private readonly INotesService _notesServices;

        public Handler(INotesService notesServices)
        {
            _notesServices = notesServices;
        }

        public async Task<IEnumerable<Note>> Handle(ListerProjetNotesQuery request, CancellationToken cancellationToken)
        {
            IEnumerable<Note> notes = await _notesServices
                .GetNotesByRelatedAsync(
                    request.ProjetId,
                    true,
                    cancellationToken);

            return notes;
        }
    }
}
