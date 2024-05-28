using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class FiltrerCoordonneesBancairesQuery : IRequest<List<AgenceCoordonneesBancaires>>
{
    public required AgenceCoordonneesBancairesFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerCoordonneesBancairesQuery, List<AgenceCoordonneesBancaires>>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<List<AgenceCoordonneesBancaires>> Handle(FiltrerCoordonneesBancairesQuery request, CancellationToken cancellationToken)
        {
            AgenceCoordonneesBancairesFiltre dto = request.Filtre;

            List<AgenceCoordonneesBancaires> liste = await _courtiersServices
                .FilterCoordonneesBancairesAsync(
                    dto,
                    cancellationToken);

            return liste;
        }
    }
}