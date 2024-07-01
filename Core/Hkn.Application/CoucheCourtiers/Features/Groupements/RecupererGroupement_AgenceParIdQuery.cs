using Hkn.Application.CoucheCourtiers.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Groupements;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Groupements;
public class RecupererGroupement_AgenceParIdQuery : IRequest<Groupement_Agence>
{
    public required Guid GroupementId { get; set; }
    public required Guid AgenceId { get; set; }

    private class Handler : IRequestHandler<RecupererGroupement_AgenceParIdQuery, Groupement_Agence>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<Groupement_Agence> Handle(RecupererGroupement_AgenceParIdQuery request, CancellationToken cancellationToken)
        {
            Groupement_Agence groupement_agence = await _courtiersServices
                 .GetGroupement_AgenceByIdAsync(
                     request.GroupementId,
                     request.AgenceId,
                     cancellationToken
                 );

            return groupement_agence;
        }
    }
}