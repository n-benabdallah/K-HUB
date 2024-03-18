using Hkn.Application.Modules.LiaisonsNotes.Notes.Interfaces;
using Hkn.Application.Modules.LiaisonsNotes.Notes.Models;
using MediatR;

namespace Hkn.Application.Modules.LiaisonsNotes.Notes.Features;
public class FiltrerNotesQuery : IRequest<List<Note>>
{
    public required NoteFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerNotesQuery, List<Note>>
    {
        private readonly INotesService _notesServices;

        public Handler(INotesService notesService)
        {
            _notesServices = notesService;
        }

        public async Task<List<Note>> Handle(FiltrerNotesQuery request, CancellationToken cancellationToken)
        {
            NoteFiltre dto = request.Filtre;

            List<Note> liste = await _notesServices
                .FilterNotesAsync(
                    dto,
                    cancellationToken);

            return liste;
        }

    }
}
