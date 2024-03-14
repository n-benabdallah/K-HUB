using Hkn.Application.Application.LiaisonsNotes.Interfaces;
using Hkn.Application.Application.LiaisonsNotes.Models;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;

namespace Hkn.Application.Application.LiaisonsNotes.Features;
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
                .FiltrerLiaisonsNotesAsync(
                    dto,
                    cancellationToken);

            return liste;
        }
    }
}
