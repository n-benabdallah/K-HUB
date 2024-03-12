using Hkn.Application.Application.LiaisonsNotes.Interfaces;
using Hkn.Application.Application.LiaisonsNotes.Models;
using MediatR;

namespace Hkn.Application.Application.LiaisonsNotes.Features;
public class RecupererLiaisonNotesIdQuery : IRequest<LiaisonNotes>
{
    public required Guid Id { get; set; }

    public class Handler : IRequestHandler<RecupererLiaisonNotesIdQuery, LiaisonNotes>
    {
        private readonly ILiaisonNotesService _liaisonsNotesServices;

        public Handler(ILiaisonNotesService liaisonsNotesService)
        {
            _liaisonsNotesServices = liaisonsNotesService;
        }

        public async Task<LiaisonNotes> Handle(RecupererLiaisonNotesIdQuery request, CancellationToken cancellationToken)
        {
            LiaisonNotes liaison = await _liaisonsNotesServices.GetLiaisonNotesIdAsync(request.Id, cancellationToken);

            return liaison;
        }
    }
}
