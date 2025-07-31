using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Mandats;

public class FiltrerMandatsQuery : IRequest<List<Mandat>>
{
    public required MandatFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerMandatsQuery, List<Mandat>>
    {
        private readonly IMandatsService _mandatsServices;

        public Handler(IMandatsService mandatsService)
        {
            _mandatsServices = mandatsService;
        }

        public async Task<List<Mandat>> Handle(FiltrerMandatsQuery request, CancellationToken cancellationToken)
        {
            MandatFiltre dto = request.Filtre;

            List<Mandat> liste = await _mandatsServices
                .FilterMandatsAsync(
                    dto,
                    cancellationToken);

            return liste;
        }
    }
}
