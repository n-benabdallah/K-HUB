using AutoMapper;
using Hkn.Application.Application.LiaisonsNotes.Enums;
using Hkn.Application.Application.LiaisonsNotes.Interfaces;
using Hkn.Application.Application.LiaisonsNotes.Models;
using MediatR;

namespace Hkn.Application.Application.LiaisonsNotes.Features;
public class RecupererLiaisonNotesCoucheMetierQuery : IRequest<List<LiaisonNote>>
{
    public required Guid CoucheMetierId { get; set; }
    public required LiaisonNoteCoucheMetier CoucheMetier { get; set; }

    public class Handler : IRequestHandler<RecupererLiaisonNotesCoucheMetierQuery, List<LiaisonNote>>
    {
        private readonly IMapper _mapper;
        private readonly ILiaisonsNotesService _liaisonsNotesServices;

        public Handler(ILiaisonsNotesService liaisonsNotesService, IMapper mapper)
        {
            _liaisonsNotesServices = liaisonsNotesService;
            _mapper = mapper;
        }

        public async Task<List<LiaisonNote>> Handle(RecupererLiaisonNotesCoucheMetierQuery request, CancellationToken cancellationToken)
        {
            LiaisonNoteFiltre dto = _mapper.Map<LiaisonNoteFiltre>(request);
            List<LiaisonNote> liste = await _liaisonsNotesServices
                .FiltrerLiaisonsNotesAsync(
                    dto, 
                    cancellationToken);

            return liste;
        }
    }
}
