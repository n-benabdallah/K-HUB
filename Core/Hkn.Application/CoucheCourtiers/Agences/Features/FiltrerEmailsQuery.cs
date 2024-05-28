using Hkn.Application.CoucheCourtiers.Agences.Interfaces;
using Hkn.Application.CoucheCourtiers.Agences.Models;
using MediatR;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class FiltrerEmailsQuery : IRequest<List<AgenceEmail>>
{
    public required AgenceEmailFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerEmailsQuery, List<AgenceEmail>>
    {
        private readonly ICourtierService _courtiersServices;

        public Handler(ICourtierService courtierService)
        {
            _courtiersServices = courtierService;
        }

        public async Task<List<AgenceEmail>> Handle(FiltrerEmailsQuery request, CancellationToken cancellationToken)
        {
            AgenceEmailFiltre? dto = request.Filtre;

            List<AgenceEmail> liste = await _courtiersServices
                .FilterEmailsAsync(
                    dto,
                    cancellationToken);

            return liste;
        }
    }
}