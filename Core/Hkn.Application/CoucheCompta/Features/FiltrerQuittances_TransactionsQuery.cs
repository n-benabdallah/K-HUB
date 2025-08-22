using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using MediatR;

namespace Hkn.Application.CoucheCompta.Features;

public class FiltrerQuittances_TransactionsQuery : IRequest<List<Quittance_Transaction>>
{
    public required Quittance_TransactionFiltre Filtre { get; set; }

    public class Handler : IRequestHandler<FiltrerQuittances_TransactionsQuery, List<Quittance_Transaction>>
    {
        private readonly IComptaService _comptaServices;

        public Handler(IComptaService comptaService)
        {
            _comptaServices = comptaService;
        }

        public async Task<List<Quittance_Transaction>> Handle(FiltrerQuittances_TransactionsQuery request, CancellationToken cancellationToken)
        {
            Quittance_TransactionFiltre? dto = request.Filtre;

            List<Quittance_Transaction> liste = await _comptaServices
                .FilterQuittances_TransactionsAsync(
                    dto,
                    cancellationToken);

            return liste;
        }
    }
}