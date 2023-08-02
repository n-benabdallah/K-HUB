using Hkn.Application.Common.Abstractions;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;
using System.Security.Claims;

namespace Hkn.Application.Modules.Notes.Features;

public class ListerNotesQuery : IRequest<IEnumerable<Note>>, IClaimsPrincipal
{
    public required ClaimsPrincipal Principal { get; set; }

    private class Handler : IRequestHandler<ListerNotesQuery, IEnumerable<Note>>
    {
        private readonly INotesService _notesServices;

        public Handler(INotesService notesServices)
        {
            _notesServices = notesServices;
        }

        public async Task<IEnumerable<Note>> Handle(ListerNotesQuery request, CancellationToken cancellationToken)
        {
            IEnumerable<Note> note = await _notesServices
                .GetNotesAsync(
                    request.Principal,
                    true,
                    cancellationToken);

            return note;
        }
    }
}
