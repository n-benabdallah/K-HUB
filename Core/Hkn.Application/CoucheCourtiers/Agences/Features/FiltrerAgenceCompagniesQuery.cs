using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class FiltrerAgenceCompagniesQuery : IRequest<List<AgenceCompagnie>>
{
    public required AgenceCompagnieFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerAgenceCompagniesQuery, List<AgenceCompagnie>>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<List<AgenceCompagnie>> Handle(FiltrerAgenceCompagniesQuery request, CancellationToken cancellationToken)
        {
            AgenceCompagnieFiltre? dto = request.Filtre;

            List<AgenceCompagnie> liste = await _courtiersServices
                .FilterCompagniesAsync(
                    dto,
                    cancellationToken);

            return liste;
        }
    }
}
