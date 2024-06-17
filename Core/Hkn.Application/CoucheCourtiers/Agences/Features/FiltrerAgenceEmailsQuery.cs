using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class FiltrerAgenceEmailsQuery : IRequest<List<AgenceEmail>>
{
    public required AgenceEmailFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerAgenceEmailsQuery, List<AgenceEmail>>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<List<AgenceEmail>> Handle(FiltrerAgenceEmailsQuery request, CancellationToken cancellationToken)
        {
            AgenceEmailFiltre? dto = request.Filtre;

            List<AgenceEmail> liste = await _courtiersServices
                .FilterAgenceEmailsAsync(
                    dto,
                    cancellationToken);

            return liste;
        }
    }
}