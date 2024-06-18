using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Models.Agences;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Features.Agences;
public class FiltrerAgenceTelephonesQuery : IRequest<List<AgenceTelephone>>
{
    public required AgenceTelephoneFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerAgenceTelephonesQuery, List<AgenceTelephone>>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<List<AgenceTelephone>> Handle(FiltrerAgenceTelephonesQuery request, CancellationToken cancellationToken)
        {
            AgenceTelephoneFiltre dto = request.Filtre;

            List<AgenceTelephone> liste = await _courtiersServices
                .FilterAgenceTelephonesAsync(
                    dto,
                    cancellationToken);

            return liste;
        }
    }
}