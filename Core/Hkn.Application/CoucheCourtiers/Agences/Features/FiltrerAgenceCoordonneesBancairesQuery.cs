using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class FiltrerAgenceCoordonneesBancairesQuery : IRequest<List<AgenceCoordonneesBancaires>>
{
    public required AgenceCoordonneesBancairesFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerAgenceCoordonneesBancairesQuery, List<AgenceCoordonneesBancaires>>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<List<AgenceCoordonneesBancaires>> Handle(FiltrerAgenceCoordonneesBancairesQuery request, CancellationToken cancellationToken)
        {
            AgenceCoordonneesBancairesFiltre dto = request.Filtre;

            List<AgenceCoordonneesBancaires> liste = await _courtiersServices
                .FilterAgenceCoordonneesBancairesAsync(
                    dto,
                    cancellationToken);

            return liste;
        }
    }
}