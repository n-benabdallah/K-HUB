using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;
using System.Security.Claims;

namespace Hkn.Application.Modules.Notes.Features;

public class ObtenirNotesQuery : IRequest<IEnumerable<Note>>
{
    public required ClaimsPrincipal Principal { get; set; }

    private class Handler : IRequestHandler<ObtenirNotesQuery, IEnumerable<Note>>
    {
        private readonly INotesService _notesServices;

        public Handler(INotesService notesServices)
        {
            _notesServices = notesServices;
        }

        public async Task<IEnumerable<Note>> Handle(ObtenirNotesQuery request, CancellationToken cancellationToken)
        {
            IEnumerable<Note> note = await _notesServices
                .GetNotesAsync(request.Principal, true, cancellationToken);

            return note;
        }
    }
}
