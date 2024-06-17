using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class FiltrerAgenceMomentsClesQuery : IRequest<List<AgenceMomentCle>>
{
    public required AgenceMomentCleFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerAgenceMomentsClesQuery, List<AgenceMomentCle>>
    {
        private readonly ICourtierService _courtiersServices;
        
        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<List<AgenceMomentCle>> Handle(FiltrerAgenceMomentsClesQuery request, CancellationToken cancellationToken)
        {
            AgenceMomentCleFiltre dto = request.Filtre;

            List<AgenceMomentCle> liste = await _courtiersServices
                .FilterAgenceMomentsClesAsync(
                    dto,
                    cancellationToken);

            return liste;
        }
    }
}