using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class FiltrerEcheancesQuery : IRequest<List<Echeance>>
{
    public required EcheanceFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerEcheancesQuery, List<Echeance>>
    {
        private readonly IComptaService _comptaServices;

        public Handler(IComptaService comptaService)
        {
            _comptaServices = comptaService;
        }

        public async Task<List<Echeance>> Handle(FiltrerEcheancesQuery request, CancellationToken cancellationToken)
        {
            EcheanceFiltre dto = request.Filtre;

            List<Echeance> liste = await _comptaServices
                .FilterEcheancesAsync(
                    dto,
                    cancellationToken);

            return liste;
        }
    }
}
