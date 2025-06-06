using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class VerifierLiensCBActifsQuery : IRequest<List<Transaction>>
{
    public class Handler : IRequestHandler<VerifierLiensCBActifsQuery, List<Transaction>>
    {
        private readonly ITransactionsService _transactionsServices;

        public Handler(ITransactionsService transactionsService)
        {
            _transactionsServices = transactionsService;
        }

        public async Task<List<Transaction>> Handle(VerifierLiensCBActifsQuery request, CancellationToken cancellationToken)
        {
            List<Transaction> liste = await _transactionsServices
                .CheckCBLinksAsync(
                    cancellationToken);

            return liste;
        }
    }
}