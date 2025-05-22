using Hkn.Application.Modules.Transactions.Interfaces;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features;

public class GenererXmlPrelevementsEnAttenteQuery : IRequest<bool>
{
    public class Handler : IRequestHandler<GenererXmlPrelevementsEnAttenteQuery, bool>
    {
        private readonly ITransactionsService _transactionsServices;

        public Handler(ITransactionsService transactionsService)
        {
            _transactionsServices = transactionsService;
        }

        public async Task<bool> Handle(GenererXmlPrelevementsEnAttenteQuery request, CancellationToken cancellationToken)
        {
            await _transactionsServices.GenerateXmlFileAsync(cancellationToken);

            return true;
        }
    }
}