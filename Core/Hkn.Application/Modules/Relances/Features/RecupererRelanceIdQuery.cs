using Hkn.Application.Modules.Relances.Interfaces;
using Hkn.Application.Modules.Relances.Models;
using MediatR;

namespace Hkn.Application.Modules.Relances.Features;
public class RecupererRelanceIdQuery : IRequest<LiaisonRelance>
{
    public required Guid Id { get; set; }

    public class Handler : IRequestHandler<RecupererRelanceIdQuery, LiaisonRelance>
    {
        private readonly ILiaisonsRelancesService _liaisonsRelancesServices;
        private readonly IRelancesService _relancesServices;

        public Handler(ILiaisonsRelancesService liaisonsNotesService, IRelancesService notesServices)
        {
            _liaisonsRelancesServices = liaisonsNotesService;
            _relancesServices = notesServices;
        }

        public async Task<LiaisonRelance> Handle(RecupererRelanceIdQuery request, CancellationToken cancellationToken)
        {
            LiaisonRelance liaison = await _liaisonsRelancesServices.GetLiaisonRelanceIdAsync(request.Id, cancellationToken);

            liaison.Relance = await _relancesServices.GetRelanceIdAsync(liaison.ExterneSystemeId, cancellationToken);

            return liaison;
        }
    }
}
