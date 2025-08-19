using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class FiltrerQuittancesQuery : IRequest<List<Quittance>>
{
    public required QuittanceFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerQuittancesQuery, List<Quittance>>
    {
        private readonly IComptaService _comptaServices;

        public Handler(IComptaService comptaService)
        {
            _comptaServices = comptaService;
        }

        public async Task<List<Quittance>> Handle(FiltrerQuittancesQuery request, CancellationToken cancellationToken)
        {
            QuittanceFiltre dto = request.Filtre;

            List<Quittance> liste = await _comptaServices
                .FilterQuittancesAsync(
                    dto,
                    cancellationToken);

            return liste;
        }
    }
}
