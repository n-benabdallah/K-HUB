using Hkn.Application.Application.LiaisonsNotes.Interfaces;
using Hkn.Application.Application.LiaisonsNotes.Models;
using MediatR;

namespace Hkn.Application.Application.LiaisonsNotes.Features;
public class RecupererLiaisonNotesIdQuery : IRequest<LiaisonNote>
{
    public required Guid Id { get; set; }

    public class Handler : IRequestHandler<RecupererLiaisonNotesIdQuery, LiaisonNote>
    {
        private readonly ILiaisonsNotesService _liaisonsNotesServices;

        public Handler(ILiaisonsNotesService liaisonsNotesService)
        {
            _liaisonsNotesServices = liaisonsNotesService;
        }

        public async Task<LiaisonNote> Handle(RecupererLiaisonNotesIdQuery request, CancellationToken cancellationToken)
        {
            LiaisonNote liaison = await _liaisonsNotesServices.GetLiaisonNotesIdAsync(request.Id, cancellationToken);

            return liaison;
        }
    }
}
