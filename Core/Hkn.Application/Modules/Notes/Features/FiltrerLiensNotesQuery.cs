using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;

namespace Hkn.Application.Modules.Notes.Features;
public class FiltrerLiensNotesQuery : IRequest<List<LienNote>>
{
    public required LienNoteFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerLiensNotesQuery, List<LienNote>>
    {
        private readonly ILiensNotesService _liensNotesServices;

        public Handler(ILiensNotesService liensNotesService)
        {
            _liensNotesServices = liensNotesService;
        }

        public async Task<List<LienNote>> Handle(FiltrerLiensNotesQuery request, CancellationToken cancellationToken)
        {
            LienNoteFiltre dto = request.Filtre;

            List<LienNote> liste = await _liensNotesServices
                .FilterLiensNotesAsync(
                    dto,
                    cancellationToken);

            List<LienNote> listeFinale = _liensNotesServices
                .FiltrerLiensAvecNotes(
                    liste,
                    request.Filtre.NoteFiltre,
                    cancellationToken);

            return listeFinale;
        }
    }
}
