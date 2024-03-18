using Hkn.Application.Modules.LiaisonsNotes.Interfaces;
using Hkn.Application.Modules.LiaisonsNotes.Models;
using MediatR;

namespace Hkn.Application.Modules.LiaisonsNotes.Features;
public class FiltrerLiaisonsNotesQuery : IRequest<List<LiaisonNote>>
{
    public required LiaisonNoteFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerLiaisonsNotesQuery, List<LiaisonNote>>
    {
        private readonly ILiaisonsNotesService _liaisonsNotesServices;

        public Handler(ILiaisonsNotesService liaisonsNotesService)
        {
            _liaisonsNotesServices = liaisonsNotesService;
        }

        public async Task<List<LiaisonNote>> Handle(FiltrerLiaisonsNotesQuery request, CancellationToken cancellationToken)
        {
            LiaisonNoteFiltre dto = request.Filtre;

            List<LiaisonNote> liste = await _liaisonsNotesServices
                .FilterLiaisonsNotesAsync(
                    dto,
                    cancellationToken);

            List<LiaisonNote> listeFinale = _liaisonsNotesServices
                .FiltrerLiaisonsAvecNotes(
                    liste,
                    request.Filtre.NoteFiltre,
                    cancellationToken);

            return listeFinale;
        }
    }
}
