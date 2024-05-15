using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class RecupererCoordonneesBancairesIdQuery : IRequest<AgenceCoordonneesBancaires>
{
    public required Guid CoordoonneesBancairesId { get; set; }

    private class Handler : IRequestHandler<RecupererCoordonneesBancairesIdQuery, AgenceCoordonneesBancaires>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<AgenceCoordonneesBancaires> Handle(RecupererCoordonneesBancairesIdQuery request, CancellationToken cancellationToken)
        {
            AgenceCoordonneesBancaires coordonnees = await _courtiersServices
                 .GetCoordonneesBancairesIdAsync(
                     request.CoordoonneesBancairesId,
                     cancellationToken
                 );

            return coordonnees;
        }
    }
}