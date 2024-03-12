using Hkn.Application.Application.LiaisonsNotes.Interfaces;
using Hkn.Application.Application.LiaisonsNotes.Models;
using Hkn.Application.Modules.Notes.Interfaces;
using Hkn.Application.Modules.Notes.Models;
using MediatR;

namespace Hkn.Application.Application.LiaisonsNotes.Features;
public class FiltrerLiaisonsNotesQuery : IRequest<List<LiaisonNotes>>
{
    public required LiaisonNotesFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerLiaisonsNotesQuery, List<LiaisonNotes>>
    {
        private readonly ILiaisonNotesService _liaisonsNotesServices;

        public Handler(ILiaisonNotesService liaisonsNotesService)
        {
            _liaisonsNotesServices = liaisonsNotesService;
        }

        public async Task<List<LiaisonNotes>> Handle(FiltrerLiaisonsNotesQuery request, CancellationToken cancellationToken)
        {
            LiaisonNotesFiltre dto = request.Filtre;

            List<LiaisonNotes> liste = await _liaisonsNotesServices
                .FiltrerLiaisonsNotesAsync(
                    dto,
                    cancellationToken);

            return liste;
        }
    }
}
