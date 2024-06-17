using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class RecupererAgenceCoordonneesBancairesParIdQuery : IRequest<AgenceCoordonneesBancaires>
{
    public required Guid CoordonneesBancairesId { get; set; }

    private class Handler : IRequestHandler<RecupererAgenceCoordonneesBancairesParIdQuery, AgenceCoordonneesBancaires>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<AgenceCoordonneesBancaires> Handle(RecupererAgenceCoordonneesBancairesParIdQuery request, CancellationToken cancellationToken)
        {
            AgenceCoordonneesBancaires coordonnees = await _courtiersServices
                 .GetAgenceCoordonneesBancairesByIdAsync(
                     request.CoordonneesBancairesId,
                     cancellationToken
                 );

            return coordonnees;
        }
    }
}