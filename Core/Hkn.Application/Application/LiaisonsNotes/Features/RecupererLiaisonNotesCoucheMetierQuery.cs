using AutoMapper;
using Hkn.Application.Application.LiaisonsNotes.Enums;
using Hkn.Application.Application.LiaisonsNotes.Interfaces;
using Hkn.Application.Application.LiaisonsNotes.Models;
using MediatR;

namespace Hkn.Application.Application.LiaisonsNotes.Features;
public class RecupererLiaisonNotesCoucheMetierQuery : IRequest<List<LiaisonNotes>>
{
    public required Guid CoucheMetierId { get; set; }
    public required CoucheMetier CoucheMetier { get; set; }

    public class Handler : IRequestHandler<RecupererLiaisonNotesCoucheMetierQuery, List<LiaisonNotes>>
    {
        private readonly IMapper _mapper;
        private readonly ILiaisonNotesService _liaisonsNotesServices;

        public Handler(ILiaisonNotesService liaisonsNotesService, IMapper mapper)
        {
            _liaisonsNotesServices = liaisonsNotesService;
            _mapper = mapper;
        }

        public async Task<List<LiaisonNotes>> Handle(RecupererLiaisonNotesCoucheMetierQuery request, CancellationToken cancellationToken)
        {
            LiaisonNotesFiltre dto = _mapper.Map<LiaisonNotesFiltre>(request);
            List<LiaisonNotes> liste = await _liaisonsNotesServices
                .FiltrerLiaisonsNotesAsync(
                    dto, 
                    cancellationToken);

            return liste;
        }
    }
}
