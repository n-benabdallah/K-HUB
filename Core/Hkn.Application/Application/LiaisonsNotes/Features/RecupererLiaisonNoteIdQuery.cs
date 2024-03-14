using Hkn.Application.Application.LiaisonsNotes.Interfaces;
using Hkn.Application.Application.LiaisonsNotes.Models;
using MediatR;

namespace Hkn.Application.Application.LiaisonsNotes.Features;
public class RecupererLiaisonNoteIdQuery : IRequest<LiaisonNote>
{
    public required Guid Id { get; set; }

    public class Handler : IRequestHandler<RecupererLiaisonNoteIdQuery, LiaisonNote>
    {
        private readonly ILiaisonsNotesService _liaisonsNotesServices;

        public Handler(ILiaisonsNotesService liaisonsNotesService)
        {
            _liaisonsNotesServices = liaisonsNotesService;
        }

        public async Task<LiaisonNote> Handle(RecupererLiaisonNoteIdQuery request, CancellationToken cancellationToken)
        {
            LiaisonNote liaison = await _liaisonsNotesServices.GetLiaisonNoteIdAsync(request.Id, cancellationToken);

            return liaison;
        }
    }
}
