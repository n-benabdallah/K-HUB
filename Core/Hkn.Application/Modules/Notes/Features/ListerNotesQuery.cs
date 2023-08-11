using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Hkn.Application.Modules.Notes.Features;

public class ListerNotesQuery : IRequest<IEnumerable<Note>>
{
    private class Handler : IRequestHandler<ListerNotesQuery, IEnumerable<Note>>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly INotesService _notesServices;

        public Handler(
            IHttpContextAccessor httpContextAccessor,
            INotesService notesServices)
        {
            _httpContextAccessor = httpContextAccessor;
            _notesServices = notesServices;
        }

        public async Task<IEnumerable<Note>> Handle(ListerNotesQuery request, CancellationToken cancellationToken)
        {
            IEnumerable<Note> notes = await _notesServices
                .GetNotesAsync(
                    true,
                    cancellationToken);

            return notes;
        }
    }
}
