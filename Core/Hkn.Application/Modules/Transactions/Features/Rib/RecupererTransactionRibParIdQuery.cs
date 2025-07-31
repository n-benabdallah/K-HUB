using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;

namespace Hkn.Application.Modules.Transactions.Features.Rib;

public class RecupererTransactionRibParIdQuery : IRequest<TransactionRib>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<RecupererTransactionRibParIdQuery, TransactionRib>
    {
        private readonly ITransactionsRibService _transactionsRibServices;

        public Handler(ITransactionsRibService transactionsRibService, IHokenDbContext context, IMapper mapper)
        {
            _transactionsRibServices = transactionsRibService;
        }

        public async Task<TransactionRib> Handle(RecupererTransactionRibParIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                TransactionRib transactionRib = await _transactionsRibServices.GetTransactionRibByIdAsync(request.Id, cancellationToken);

                return transactionRib;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
